using System;
using System.Collections.Generic;

namespace BL.Dtos
{
    // ─── Individual metric DTOs ────────────────────────────────────────────────

    public class TotalIncomeDto
    {
        public decimal TotalIncome { get; set; }
        public int TransactionCount { get; set; }
    }

    public class TotalExpensesDto
    {
        public decimal TotalExpenses { get; set; }
        public int TransactionCount { get; set; }
    }

    public class NetBalanceDto
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetBalance { get; set; }
    }

    // ─── Monthly spending overview ─────────────────────────────────────────────

    public class MonthlySpendingDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetBalance { get; set; }
    }

    // ─── Category spending breakdown ──────────────────────────────────────────

    public class CategorySpendingDto
    {
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public int TransactionCount { get; set; }
        public decimal PercentageOfTotal { get; set; }
    }

    // ─── Month-over-month percentage change ───────────────────────────────────

    public class PercentageChangeDto
    {
        /// <summary>Positive = more income vs last month, Negative = less income.</summary>
        public decimal IncomeChange { get; set; }

        /// <summary>Positive = more expenses vs last month, Negative = less expenses (good).</summary>
        public decimal ExpenseChange { get; set; }

        /// <summary>Positive = balance improved vs last month.</summary>
        public decimal NetBalanceChange { get; set; }
    }

    // ─── AI-powered daily budget summary ─────────────────────────────────────

    public class AIBudgetSummaryDto
    {
        /// <summary>How much is safe to spend today based on income and days remaining.</summary>
        public decimal SafeDailySpending { get; set; }

        /// <summary>Remaining balance for today (can be negative if overspent).</summary>
        public decimal RemainingForToday { get; set; }

        /// <summary>Total expenses so far this month.</summary>
        public decimal SpentThisMonth { get; set; }

        /// <summary>Monthly income baseline from user profile.</summary>
        public decimal MonthlyIncome { get; set; }

        /// <summary>True when the user has exceeded the proportional budget for this day.</summary>
        public bool IsOverBudget { get; set; }

        /// <summary>Days remaining in the current month (including today).</summary>
        public int DaysRemainingInMonth { get; set; }

        /// <summary>Optional warning/advice message.</summary>
        public string WarningMessage { get; set; } = string.Empty;
    }

    // ─── Full dashboard summary ────────────────────────────────────────────────

    public class DashboardSummaryDto
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetBalance { get; set; }
        public int TotalTransactions { get; set; }

        public PercentageChangeDto PercentageChange { get; set; } = new();
        public AIBudgetSummaryDto AIBudget { get; set; } = new();

        public List<MonthlySpendingDto> MonthlyOverview { get; set; } = new();
        public List<CategorySpendingDto> CategoryBreakdown { get; set; } = new();
        public List<TransactionResponseDto> RecentTransactions { get; set; } = new();
    }
}
