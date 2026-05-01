using BL.Dtos;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BL.Contracts
{
    public interface IGoalService
    {
        /// <summary>Create a new saving goal for the user.</summary>
        Task<GoalResponseDto> CreateGoalAsync(string userId, CreateGoalDto dto);

        /// <summary>Update an existing goal that belongs to the user.</summary>
        Task<GoalResponseDto> UpdateGoalAsync(string userId, UpdateGoalDto dto);

        /// <summary>Soft-delete a goal. Returns false when not found.</summary>
        Task<bool> DeleteGoalAsync(string userId, Guid goalId);

        /// <summary>Get all active goals for the user, enriched with progress data.</summary>
        Task<IEnumerable<GoalResponseDto>> GetGoalsAsync(string userId);

        /// <summary>Get progress details for a single goal.</summary>
        Task<GoalProgressDto> GetGoalProgressAsync(string userId, Guid goalId);

        /// <summary>Estimate how long it will take to reach a goal based on the user's saving profile.</summary>
        Task<GoalTimeEstimateDto> EstimateTimeToGoalAsync(string userId, Guid goalId);
    }
}
