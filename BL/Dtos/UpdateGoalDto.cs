using System;
using System.ComponentModel.DataAnnotations;

namespace BL.Dtos
{
    public class UpdateGoalDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required, MaxLength(150)]
        public string Title { get; set; }

        [Required]
        [Range(1, 999999999, ErrorMessage = "Target amount must be greater than 0.")]
        public decimal TargetAmount { get; set; }

        [Range(0, 999999999)]
        public decimal CurrentAmount { get; set; }

        [Required]
        public DateTime Deadline { get; set; }
    }
}
