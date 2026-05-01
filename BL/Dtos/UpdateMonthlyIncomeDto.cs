using System.ComponentModel.DataAnnotations;

namespace BL.Dtos
{
    public class UpdateMonthlyIncomeDto
    {
        [Range(0, double.MaxValue)]
        public decimal MonthlyIncome { get; set; }
    }
}
