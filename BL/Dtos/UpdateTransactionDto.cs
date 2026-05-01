using System.ComponentModel.DataAnnotations;
using Domain;

namespace BL.Dtos
{
    public class UpdateTransactionDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public Guid CategoryId { get; set; }

        [Required]
        [Range(0.01, 999999999)]
        public decimal Amount { get; set; }

        [Required]
        public TransactionType Type { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        public DateTime TransactionDate { get; set; }
    }
}
