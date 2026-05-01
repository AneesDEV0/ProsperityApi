using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BL.Dtos;

namespace BL.Contracts
{
    public interface IDashboardService
    {
        /// <summary>Returns the total income for the current user (optionally filtered by date range).</summary>
        Task<TotalIncomeDto> GetTotalIncomeAsync(string userId, DateTime? startDate, DateTime? endDate);

        /// <summary>Returns the total expenses for the current user (optionally filtered by date range).</summary>
        Task<TotalExpensesDto> GetTotalExpensesAsync(string userId, DateTime? startDate, DateTime? endDate);

        /// <summary>Returns income, expenses, and net balance for the current user.</summary>
        Task<NetBalanceDto> GetNetBalanceAsync(string userId, DateTime? startDate, DateTime? endDate);

        /// <summary>Returns a month-by-month overview (last N months) for the current user.</summary>
        Task<List<MonthlySpendingDto>> GetMonthlyOverviewAsync(string userId, int months = 6);

        /// <summary>Returns a breakdown of spending per category (expenses only) for the current user.</summary>
        Task<List<CategorySpendingDto>> GetCategoryBreakdownAsync(string userId, DateTime? startDate, DateTime? endDate);

        /// <summary>Returns the most recent transactions for the current user.</summary>
        Task<List<TransactionResponseDto>> GetRecentTransactionsAsync(string userId, int count = 10);

        /// <summary>Returns a combined dashboard summary for the current user.</summary>
        Task<DashboardSummaryDto> GetDashboardSummaryAsync(string userId, int recentTransactionsCount = 5, int monthlyOverviewMonths = 6);
    }
}
