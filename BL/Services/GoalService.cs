using AutoMapper;
using BL.Contracts;
using BL.Dtos;
using DAL.Context;
using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BL.Services
{
    public class GoalService : IGoalService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public GoalService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // ─────────────────────────────────────────────────────────────
        // Helpers
        // ─────────────────────────────────────────────────────────────

        private static GoalResponseDto Enrich(TbGoal goal)
        {
            var remaining = Math.Max(goal.TargetAmount - goal.CurrentAmount, 0);
            var progress = goal.TargetAmount > 0
                ? Math.Min(Math.Round(goal.CurrentAmount / goal.TargetAmount * 100, 2), 100)
                : 0;

            return new GoalResponseDto
            {
                Id                = goal.Id,
                Title             = goal.Title,
                TargetAmount      = goal.TargetAmount,
                CurrentAmount     = goal.CurrentAmount,
                Deadline          = goal.Deadline,
                CreatedAt         = goal.CreatedAt,
                ProgressPercent   = progress,
                RemainingAmount   = remaining,
                IsCompleted       = remaining == 0,
                IsDeadlinePassed  = goal.Deadline < DateTime.UtcNow
            };
        }

        // ─────────────────────────────────────────────────────────────
        // CRUD
        // ─────────────────────────────────────────────────────────────

        public async Task<GoalResponseDto> CreateGoalAsync(string userId, CreateGoalDto dto)
        {
            var goal = _mapper.Map<TbGoal>(dto);
            goal.UserId = userId;

            await _context.TbGoals.AddAsync(goal);
            await _context.SaveChangesAsync();

            return Enrich(goal);
        }

        public async Task<GoalResponseDto> UpdateGoalAsync(string userId, UpdateGoalDto dto)
        {
            var goal = await _context.TbGoals
                .FirstOrDefaultAsync(g => g.Id == dto.Id && g.UserId == userId);

            if (goal == null)
                return null;

            _mapper.Map(dto, goal);
            goal.UpdatedAt = DateTime.UtcNow;

            _context.TbGoals.Update(goal);
            await _context.SaveChangesAsync();

            return Enrich(goal);
        }

        public async Task<bool> DeleteGoalAsync(string userId, Guid goalId)
        {
            var goal = await _context.TbGoals
                .FirstOrDefaultAsync(g => g.Id == goalId && g.UserId == userId);

            if (goal == null)
                return false;

            goal.CurrentState = 1;   // soft delete
            _context.TbGoals.Update(goal);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<GoalResponseDto>> GetGoalsAsync(string userId)
        {
            var goals = await _context.TbGoals
                .Where(g => g.UserId == userId)
                .OrderBy(g => g.Deadline)
                .ToListAsync();

            var result = new List<GoalResponseDto>(goals.Count);
            foreach (var g in goals)
                result.Add(Enrich(g));

            return result;
        }

        // ─────────────────────────────────────────────────────────────
        // Progress
        // ─────────────────────────────────────────────────────────────

        public async Task<GoalProgressDto> GetGoalProgressAsync(string userId, Guid goalId)
        {
            var goal = await _context.TbGoals
                .FirstOrDefaultAsync(g => g.Id == goalId && g.UserId == userId);

            if (goal == null)
                return null;

            var remaining = Math.Max(goal.TargetAmount - goal.CurrentAmount, 0);
            var progress = goal.TargetAmount > 0
                ? Math.Min(Math.Round(goal.CurrentAmount / goal.TargetAmount * 100, 2), 100)
                : 0;

            return new GoalProgressDto
            {
                ProgressPercent = progress,
                RemainingAmount = remaining,
                IsCompleted     = remaining == 0
            };
        }

        // ─────────────────────────────────────────────────────────────
        // Time estimate
        // ─────────────────────────────────────────────────────────────

        public async Task<GoalTimeEstimateDto> EstimateTimeToGoalAsync(string userId, Guid goalId)
        {
            var goal = await _context.TbGoals
                .FirstOrDefaultAsync(g => g.Id == goalId && g.UserId == userId);

            if (goal == null)
                return null;

            var remaining = Math.Max(goal.TargetAmount - goal.CurrentAmount, 0);

            if (remaining == 0)
            {
                return new GoalTimeEstimateDto
                {
                    RemainingAmount          = 0,
                    IsCompleted              = true,
                    EstimatedMonthsToComplete = 0,
                    ProjectedCompletionDate  = DateTime.UtcNow,
                    Message                  = "🎉 Congratulations! You have already reached this goal."
                };
            }

            // Load user's financial profile
            var profile = await _context.TbUserProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null || profile.SavingRate <= 0 || profile.MonthlyIncome <= 0)
            {
                return new GoalTimeEstimateDto
                {
                    RemainingAmount = remaining,
                    IsCompleted     = false,
                    Message         = "Set your monthly income and saving rate in your profile to get a time estimate."
                };
            }

            var monthlySaving = profile.MonthlyIncome * profile.SavingRate / 100m;
            var monthsNeeded  = Math.Ceiling((double)(remaining / monthlySaving));
            var projectedDate = DateTime.UtcNow.AddMonths((int)monthsNeeded);

            return new GoalTimeEstimateDto
            {
                RemainingAmount           = remaining,
                MonthlySavingAmount       = monthlySaving,
                EstimatedMonthsToComplete = (decimal)monthsNeeded,
                ProjectedCompletionDate   = projectedDate,
                IsCompleted               = false,
                Message = $"At your current saving rate of {profile.SavingRate}% " +
                          $"({monthlySaving:F2}/month), you will reach this goal in " +
                          $"~{monthsNeeded} month(s) by {projectedDate:MMMM yyyy}."
            };
        }
    }
}
