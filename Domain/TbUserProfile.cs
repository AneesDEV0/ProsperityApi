using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class TbUserProfile : BaseTable
    {
        [Required]
        public string UserId { get; set; }

        public TbUser User { get; set; }

        [Range(0, double.MaxValue)]
        public decimal MonthlyIncome { get; set; }

        [Range(0, 100)]
        public int SavingRate { get; set; } // %

        [MaxLength(255)]
        public string FinancialGoalType { get; set; }

        [MaxLength(3)]
        public string PreferredCurrency { get; set; }

        public DateTime? LastSalaryConfirmationDate { get; set; }
    }
}
