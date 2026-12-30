namespace ServiceTracker.Contracts.DTOs.ServiceStatistics
{
    public class ServiceStatisticsDto
    {
        public int InvoiceCount { get; set; }

        public decimal TotalSpent { get; set; }

        public decimal PendingAmount { get; set; }

        // Promedio por mes con facturas
        public decimal AverageExpense { get; set; }

        public MonthlyStatisticsDto? HighestExpense { get; set; }

        public MonthlyStatisticsDto? LowestExpense { get; set; }

        // Último mes con facturas contra el anterior con facturas
        public ExpenseChangeDto? MonthlyChange { get; set; }

        // Último mes con facturas contra el mismo mes del año anterior
        public ExpenseChangeDto? YearlyChange { get; set; }

        // Ordenados del más antiguo al más reciente
        public IReadOnlyList<MonthlyStatisticsDto> Months { get; set; } = [];
    }
}
