using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class TbCategory : BaseTable
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }

        public bool IsDefault { get; set; }

        public ICollection<TbTransaction> Transactions { get; set; }
    }
}
