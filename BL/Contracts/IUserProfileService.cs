using BL.Dtos;
using System.Threading.Tasks;

namespace BL.Contracts
{
    public interface IUserProfileService
    {
        Task<UserProfileDto> GetUserProfileAsync(string userId);
        Task<bool> UpdateMonthlyIncomeAsync(string userId, UpdateMonthlyIncomeDto dto);
        Task<bool> UpdateFinancialGoalTypeAsync(string userId, UpdateFinancialGoalTypeDto dto);
        Task<bool> UpdatePreferredCurrencyAsync(string userId, UpdatePreferredCurrencyDto dto);
        Task<bool> UpdateUserProfileAsync(string userId, UpdateUserProfileDto dto);
        Task<bool> UpdateSavingRateAsync(string userId, UpdateSavingRateDto dto);

        // Savings Box
        Task<SavingsSummaryDto> GetSavingsSummaryAsync(string userId);
        Task<bool> AddSavingsDepositAsync(string userId, AddSavingsDto dto);
    }
}
