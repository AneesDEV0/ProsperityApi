using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class TbInsight : BaseTable
    {
        [Required]
        public string UserId { get; set; }

        public TbUser User { get; set; }

        [Required, MaxLength(500)]
        public string Content { get; set; }
    }
}
