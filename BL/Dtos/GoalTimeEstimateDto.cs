using System;

namespace BL.Dtos
{
    public class GoalTimeEstimateDto
    {
        /// <summary>Amount still needed to reach the target.</summary>
        public decimal RemainingAmount { get; set; }

        /// <summary>
        /// Monthly saving amount used in the estimate (MonthlyIncome * SavingRate / 100).
        /// Returns null when profile is missing or saving rate is 0.
        /// </summary>
        public decimal? MonthlySavingAmount { get; set; }

        /// <summary>
        /// Estimated months to reach the goal at the current saving rate.
        /// Null when saving rate is 0 or goal is already completed.
        /// </summary>
        public decimal? EstimatedMonthsToComplete { get; set; }

        /// <summary>Projected completion date based on the estimate.</summary>
        public DateTime? ProjectedCompletionDate { get; set; }

        /// <summary>Whether the goal has already been fully funded.</summary>
        public bool IsCompleted { get; set; }

        /// <summary>Human-readable message describing the estimate.</summary>
        public string Message { get; set; }
    }
}
