using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class TbGoal : BaseTable
    {
        [Required]
        public string UserId { get; set; }

        public TbUser User { get; set; }

        [Required, MaxLength(150)]
        public string Title { get; set; }

        [Required]
        [Range(1, 999999999)]
        public decimal TargetAmount { get; set; }

        [Range(0, 999999999)]
        public decimal CurrentAmount { get; set; }

        [Required]
        public DateTime Deadline { get; set; }
    }
}
