using System.ComponentModel.DataAnnotations;

namespace BL.Dtos
{
    public class UpdateSavingRateDto
    {
        /// <summary>
        /// Percentage of monthly income the user wants to save (0–100).
        /// </summary>
        [Required]
        [Range(0, 100, ErrorMessage = "SavingRate must be between 0 and 100.")]
        public int SavingRate { get; set; }
    }
}
