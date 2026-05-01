using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class TbAlert : BaseTable
    {
        [Required]
        public string UserId { get; set; }

        public TbUser User { get; set; }

        [Required, MaxLength(250)]
        public string Message { get; set; }

        public bool IsRead { get; set; } = false;
    }
}
