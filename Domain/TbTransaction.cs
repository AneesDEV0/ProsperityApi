using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class TbTransaction : BaseTable
    {
        [Required]
        public string UserId { get; set; }

        [Required]
        public TbUser User { get; set; }

        [Required]
        public Guid CategoryId { get; set; }

        public TbCategory Category { get; set; }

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
