namespace BL.Dtos
{
    public class GoalProgressDto
    {
        /// <summary>Percentage of the goal completed (0–100).</summary>
        public decimal ProgressPercent { get; set; }

        /// <summary>Amount still needed to reach the target.</summary>
        public decimal RemainingAmount { get; set; }

        /// <summary>Whether the goal has been fully funded.</summary>
        public bool IsCompleted { get; set; }
    }
}
