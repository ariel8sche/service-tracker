namespace ServiceTracker.Contracts.DTOs.ServiceStatistics
{
    public class MonthlyStatisticsDto
    {
        // Primer día del mes
        public DateTime Month { get; set; }

        public decimal TotalAmount { get; set; }

        // null en el primer mes, porque no hay con qué comparar
        public ExpenseChangeDto? Change { get; set; }
    }
}
