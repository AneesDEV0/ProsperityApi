namespace BL.Dtos
{
    public class SavingsSummaryDto
    {
        /// <summary>Total savings accumulated across all time.</summary>
        public decimal TotalSavings { get; set; }

        /// <summary>Monthly saving target = (MonthlyIncome * SavingRate) / 100.</summary>
        public decimal MonthlyTarget { get; set; }

        /// <summary>Amount saved in the current calendar month.</summary>
        public decimal CurrentMonthSaved { get; set; }

        /// <summary>How much is still needed to hit the monthly target.</summary>
        public decimal RemainingForMonth { get; set; }

        /// <summary>The user's configured saving rate (%).</summary>
        public int SavingRate { get; set; }

        /// <summary>The user's monthly income used for calculations.</summary>
        public decimal MonthlyIncome { get; set; }

        /// <summary>How many months of savings deposits are on record.</summary>
        public int MonthsRecorded { get; set; }
    }
}
