using System.ComponentModel.DataAnnotations;

namespace BL.Dtos
{
    public class UpdatePreferredCurrencyDto
    {
        [MaxLength(3)]
        public string PreferredCurrency { get; set; }
    }
}
