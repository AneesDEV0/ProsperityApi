using System.ComponentModel.DataAnnotations;

namespace BL.Dtos
{
    public class UserProfileDto
    {
        public decimal MonthlyIncome { get; set; }
        public int SavingRate { get; set; }
        public string FinancialGoalType { get; set; }
        public string PreferredCurrency { get; set; }
        public DateTime? LastSalaryConfirmationDate { get; set; }
    }
}
