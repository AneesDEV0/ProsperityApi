using System.ComponentModel.DataAnnotations;

namespace BL.Dtos
{
    public class UpdateFinancialGoalTypeDto
    {
        [MaxLength(255)]
        public string FinancialGoalType { get; set; }
    }
}
