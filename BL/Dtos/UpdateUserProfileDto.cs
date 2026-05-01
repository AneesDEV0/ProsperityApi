using System.ComponentModel.DataAnnotations;

namespace BL.Dtos
{
    public class UpdateUserProfileDto
    {
        [Range(0, double.MaxValue)]
        public decimal MonthlyIncome { get; set; }

        [Range(0, 100)]
        public int SavingRate { get; set; }

        [MaxLength(255)]
        public string FinancialGoalType { get; set; }

        [MaxLength(3)]
        public string PreferredCurrency { get; set; }
    }
}
