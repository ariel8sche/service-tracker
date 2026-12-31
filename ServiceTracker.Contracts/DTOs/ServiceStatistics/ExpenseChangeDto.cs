namespace ServiceTracker.Contracts.DTOs.ServiceStatistics
{
    public class ExpenseChangeDto
    {
        public DateTime FromMonth { get; set; }

        public DateTime ToMonth { get; set; }

        public decimal Amount { get; set; }

        // null cuando el mes de referencia sumó cero: el porcentaje no existe
        public decimal? Percentage { get; set; }
    }
}
