using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceTracker.Contracts.DTOs.MonthlyExpenses
{
    public class MonthlyExpensesDto
    {
        public string Month { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
