using ServiceTracker.Contracts.DTOs.MonthlyExpenses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceTracker.Contracts.DTOs.ServiceStatistics
{
    public class ServiceStatisticsDto
    {
        public decimal AverageExpense { get; set; }

        public decimal TotalSpent { get; set; }

        public MonthlyExpensesDto HighestExpense { get; set; }

        public MonthlyExpensesDto LowestExpense { get; set; }

        public decimal MonthlyChangePercentage { get; set; }
    }
}
