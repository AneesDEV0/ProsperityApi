using AutoMapper;
using BL.Contracts;
using BL.Dtos;
using DAL.Context;
using Domain;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace BL.Services
{
    public class UserProfileService : IUserProfileService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public UserProfileService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        private async Task<TbUserProfile> GetOrCreateProfileAsync(string userId)
        {
            var profile = await _context.TbUserProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                try
                {
                    profile = new TbUserProfile 
                    { 
                        UserId = userId,
                        FinancialGoalType = "General",
                        PreferredCurrency = "USD"
                    };
                    _context.TbUserProfiles.Add(profile);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    // A concurrent request might have already created it. 
                    // Clear the tracker to avoid tracking issues, and fetch it again.
                    _context.ChangeTracker.Clear();
                    profile = await _context.TbUserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
                    if (profile == null) throw; // Rethrow if it's still null (should not happen)
                }
            }

            return profile;
        }

        public async Task<UserProfileDto> GetUserProfileAsync(string userId)
        {
            var profile = await GetOrCreateProfileAsync(userId);
            return _mapper.Map<UserProfileDto>(profile);
        }

        public async Task<bool> UpdateMonthlyIncomeAsync(string userId, UpdateMonthlyIncomeDto dto)
        {
            var profile = await GetOrCreateProfileAsync(userId);
            profile.MonthlyIncome = dto.MonthlyIncome;
            profile.LastSalaryConfirmationDate = DateTime.UtcNow;
            _context.TbUserProfiles.Update(profile);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateFinancialGoalTypeAsync(string userId, UpdateFinancialGoalTypeDto dto)
        {
            var profile = await GetOrCreateProfileAsync(userId);
            profile.FinancialGoalType = dto.FinancialGoalType;
            _context.TbUserProfiles.Update(profile);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdatePreferredCurrencyAsync(string userId, UpdatePreferredCurrencyDto dto)
        {
            var profile = await GetOrCreateProfileAsync(userId);
            profile.PreferredCurrency = dto.PreferredCurrency;
            _context.TbUserProfiles.Update(profile);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateUserProfileAsync(string userId, UpdateUserProfileDto dto)
        {
            var profile = await GetOrCreateProfileAsync(userId);
            
            profile.MonthlyIncome = dto.MonthlyIncome;
            profile.SavingRate = dto.SavingRate;
            profile.FinancialGoalType = dto.FinancialGoalType;
            profile.PreferredCurrency = dto.PreferredCurrency;

            _context.TbUserProfiles.Update(profile);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateSavingRateAsync(string userId, UpdateSavingRateDto dto)
        {
            var profile = await GetOrCreateProfileAsync(userId);
            profile.SavingRate = dto.SavingRate;
            _context.TbUserProfiles.Update(profile);
            return await _context.SaveChangesAsync() > 0;
        }

        // ─── Savings Box ─────────────────────────────────────────────────────────

        private static readonly Guid SavingsCategoryId =
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

        public async Task<SavingsSummaryDto> GetSavingsSummaryAsync(string userId)
        {
            var profile = await GetOrCreateProfileAsync(userId);

            var now = DateTime.UtcNow;
            var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

            var allSavings = await _context.TbTransactions
                .Where(t => t.UserId == userId && t.Type == Domain.TransactionType.Savings)
                .ToListAsync();

            var totalSavings = allSavings.Sum(t => t.Amount);
            var currentMonthSaved = allSavings
                .Where(t => t.TransactionDate >= startOfMonth)
                .Sum(t => t.Amount);

            var monthlyTarget = profile.SavingRate > 0
                ? Math.Round(profile.MonthlyIncome * profile.SavingRate / 100m, 2)
                : 0m;

            var remaining = Math.Max(0m, monthlyTarget - currentMonthSaved);

            // Count distinct months that have at least one savings deposit
            var monthsRecorded = allSavings
                .Select(t => new { t.TransactionDate.Year, t.TransactionDate.Month })
                .Distinct()
                .Count();

            return new SavingsSummaryDto
            {
                TotalSavings = totalSavings,
                MonthlyTarget = monthlyTarget,
                CurrentMonthSaved = currentMonthSaved,
                RemainingForMonth = remaining,
                SavingRate = profile.SavingRate,
                MonthlyIncome = profile.MonthlyIncome,
                MonthsRecorded = monthsRecorded
            };
        }

        public async Task<bool> AddSavingsDepositAsync(string userId, AddSavingsDto dto)
        {
            var transaction = new Domain.TbTransaction
            {
                UserId = userId,
                CategoryId = SavingsCategoryId,
                Amount = dto.Amount,
                Type = Domain.TransactionType.Savings,
                Description = string.IsNullOrWhiteSpace(dto.Description)
                    ? "Savings deposit"
                    : dto.Description,
                TransactionDate = dto.Date?.ToUniversalTime() ?? DateTime.UtcNow
            };

            await _context.TbTransactions.AddAsync(transaction);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
