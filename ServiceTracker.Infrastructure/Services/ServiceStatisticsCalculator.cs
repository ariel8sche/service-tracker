using ServiceTracker.Contracts.DTOs.Invoices;
using ServiceTracker.Contracts.DTOs.ServiceStatistics;

namespace ServiceTracker.Infrastructure.Services
{
    public static class ServiceStatisticsCalculator
    {
        public static ServiceStatisticsDto Calculate(IEnumerable<InvoiceDto> invoices)
        {
            var invoiceList = invoices.ToList();

            if (invoiceList.Count == 0)
                return new ServiceStatisticsDto();

            var months = invoiceList
                .GroupBy(i => new DateTime(i.Date.Year, i.Date.Month, 1))
                .OrderBy(g => g.Key)
                .Select(g => new MonthlyStatisticsDto
                {
                    Month = g.Key,
                    TotalAmount = g.Sum(i => i.Amount)
                })
                .ToList();

            for (var i = 1; i < months.Count; i++)
                months[i].Change = CalculateChange(months[i - 1], months[i]);

            var latest = months[^1];
            var sameMonthLastYear = months
                .FirstOrDefault(m => m.Month == latest.Month.AddYears(-1));

            return new ServiceStatisticsDto
            {
                InvoiceCount = invoiceList.Count,
                TotalSpent = invoiceList.Sum(i => i.Amount),
                PendingAmount = invoiceList.Where(i => !i.IsPaid).Sum(i => i.Amount),
                AverageExpense = months.Average(m => m.TotalAmount),
                HighestExpense = months.MaxBy(m => m.TotalAmount),
                LowestExpense = months.MinBy(m => m.TotalAmount),
                MonthlyChange = latest.Change,
                YearlyChange = sameMonthLastYear == null
                    ? null
                    : CalculateChange(sameMonthLastYear, latest),
                Months = months
            };
        }

        private static ExpenseChangeDto CalculateChange(
            MonthlyStatisticsDto from,
            MonthlyStatisticsDto to)
        {
            var amount = to.TotalAmount - from.TotalAmount;

            return new ExpenseChangeDto
            {
                FromMonth = from.Month,
                ToMonth = to.Month,
                Amount = amount,
                Percentage = from.TotalAmount == 0
                    ? null
                    : Math.Round(amount / from.TotalAmount * 100, 1, MidpointRounding.AwayFromZero)
            };
        }
    }
}
