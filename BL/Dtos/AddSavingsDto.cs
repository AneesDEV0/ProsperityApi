using System.ComponentModel.DataAnnotations;

namespace BL.Dtos
{
    public class AddSavingsDto
    {
        [Required]
        [Range(0.01, 999999999, ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>Optional override date (defaults to today if not provided).</summary>
        public DateTime? Date { get; set; }
    }
}
