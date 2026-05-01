using System;

namespace BL.Dtos
{
    public class GoalResponseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal CurrentAmount { get; set; }
        public DateTime Deadline { get; set; }
        public DateTime CreatedAt { get; set; }

        /// <summary>Percentage of the goal completed (0–100).</summary>
        public decimal ProgressPercent { get; set; }

        /// <summary>Amount still needed to reach the target.</summary>
        public decimal RemainingAmount { get; set; }

        /// <summary>Whether the deadline has already passed.</summary>
        public bool IsDeadlinePassed { get; set; }

        /// <summary>Whether the goal has been fully funded.</summary>
        public bool IsCompleted { get; set; }
    }
}
