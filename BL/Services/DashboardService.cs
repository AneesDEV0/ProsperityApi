using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using BL.Contracts;
using BL.Dtos;
using DAL.Context;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace BL.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public DashboardService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // ─── Helpers ────────────────────────────────────────────────────────────

        private IQueryable<TbTransaction> ActiveTransactions(string userId)
            => _context.TbTransactions
                       .Where(t => t.UserId == userId && t.CurrentState == 0);

        // ─── Total Income ────────────────────────────────────────────────────────

        public async Task<TotalIncomeDto> GetTotalIncomeAsync(string userId, DateTime? startDate, DateTime? endDate)
        {
            var query = ActiveTransactions(userId)
                .Where(t => t.Type == TransactionType.Income);

            if (startDate.HasValue) query = query.Where(t => t.TransactionDate >= startDate.Value);
            if (endDate.HasValue)   query = query.Where(t => t.TransactionDate <= endDate.Value);

            return new TotalIncomeDto
            {
                TotalIncome      = await query.SumAsync(t => (decimal?)t.Amount) ?? 0m,
                TransactionCount = await query.CountAsync()
            };
        }

        // ─── Total Expenses ──────────────────────────────────────────────────────

        public async Task<TotalExpensesDto> GetTotalExpensesAsync(string userId, DateTime? startDate, DateTime? endDate)
        {
            var query = ActiveTransactions(userId)
                .Where(t => t.Type == TransactionType.Expense);

            if (startDate.HasValue) query = query.Where(t => t.TransactionDate >= startDate.Value);
            if (endDate.HasValue)   query = query.Where(t => t.TransactionDate <= endDate.Value);

            return new TotalExpensesDto
            {
                TotalExpenses    = await query.SumAsync(t => (decimal?)t.Amount) ?? 0m,
                TransactionCount = await query.CountAsync()
            };
        }

        // ─── Net Balance ─────────────────────────────────────────────────────────

        public async Task<NetBalanceDto> GetNetBalanceAsync(string userId, DateTime? startDate, DateTime? endDate)
        {
            var query = ActiveTransactions(userId);

            if (startDate.HasValue) query = query.Where(t => t.TransactionDate >= startDate.Value);
            if (endDate.HasValue)   query = query.Where(t => t.TransactionDate <= endDate.Value);

            var data = await query
                .GroupBy(t => t.Type)
                .Select(g => new { Type = g.Key, Total = g.Sum(t => t.Amount) })
                .ToListAsync();

            var income   = data.FirstOrDefault(d => d.Type == TransactionType.Income)?.Total  ?? 0m;
            var expenses = data.FirstOrDefault(d => d.Type == TransactionType.Expense)?.Total ?? 0m;

            return new NetBalanceDto
            {
                TotalIncome    = income,
                TotalExpenses  = expenses,
                NetBalance     = income - expenses
            };
        }

        // ─── Monthly Overview ────────────────────────────────────────────────────

        public async Task<List<MonthlySpendingDto>> GetMonthlyOverviewAsync(string userId, int months = 6)
        {
            var cutoff = DateTime.UtcNow.Date.AddMonths(-(months - 1));
            cutoff = new DateTime(cutoff.Year, cutoff.Month, 1);   // start of first month

            var raw = await ActiveTransactions(userId)
                .Where(t => t.TransactionDate >= cutoff)
                .Select(t => new { t.TransactionDate, t.Type, t.Amount })
                .ToListAsync();

            var grouped = raw
                .GroupBy(t => new { t.TransactionDate.Year, t.TransactionDate.Month })
                .Select(g => new MonthlySpendingDto
                {
                    Year          = g.Key.Year,
                    Month         = g.Key.Month,
                    MonthName     = CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(g.Key.Month),
                    TotalIncome   = g.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount),
                    TotalExpenses = g.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount),
                })
                .ToList();

            foreach (var m in grouped) m.NetBalance = m.TotalIncome - m.TotalExpenses;

            // Fill in months with zero data so the caller always gets `months` entries
            var result = new List<MonthlySpendingDto>();
            for (int i = months - 1; i >= 0; i--)
            {
                var date  = DateTime.UtcNow.Date.AddMonths(-i);
                var entry = grouped.FirstOrDefault(g => g.Year == date.Year && g.Month == date.Month)
                    ?? new MonthlySpendingDto
                    {
                        Year      = date.Year,
                        Month     = date.Month,
                        MonthName = CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(date.Month)
                    };
                result.Add(entry);
            }

            return result;
        }

        // ─── Category Breakdown ──────────────────────────────────────────────────

        public async Task<List<CategorySpendingDto>> GetCategoryBreakdownAsync(string userId, DateTime? startDate, DateTime? endDate)
        {
            var query = ActiveTransactions(userId)
                .Include(t => t.Category)
                .Where(t => t.Type == TransactionType.Expense);

            if (startDate.HasValue) query = query.Where(t => t.TransactionDate >= startDate.Value);
            if (endDate.HasValue)   query = query.Where(t => t.TransactionDate <= endDate.Value);

            var grouped = await query
                .GroupBy(t => new { t.CategoryId, t.Category.Name })
                .Select(g => new
                {
                    CategoryId       = g.Key.CategoryId,
                    CategoryName     = g.Key.Name,
                    TotalAmount      = g.Sum(t => t.Amount),
                    TransactionCount = g.Count()
                })
                .OrderByDescending(g => g.TotalAmount)
                .ToListAsync();

            var grandTotal = grouped.Sum(g => g.TotalAmount);

            return grouped.Select(g => new CategorySpendingDto
            {
                CategoryId        = g.CategoryId,
                CategoryName      = g.CategoryName,
                TotalAmount       = g.TotalAmount,
                TransactionCount  = g.TransactionCount,
                PercentageOfTotal = grandTotal > 0 ? Math.Round(g.TotalAmount / grandTotal * 100, 2) : 0
            }).ToList();
        }

        // ─── Recent Transactions ─────────────────────────────────────────────────

        public async Task<List<TransactionResponseDto>> GetRecentTransactionsAsync(string userId, int count = 10)
        {
            var transactions = await ActiveTransactions(userId)
                .Include(t => t.Category)
                .OrderByDescending(t => t.TransactionDate)
                .Take(count)
                .ToListAsync();

            return _mapper.Map<List<TransactionResponseDto>>(transactions);
        }

        // ─── Full Dashboard Summary ──────────────────────────────────────────────

        public async Task<DashboardSummaryDto>  GetDashboardSummaryAsync(string userId, int recentTransactionsCount = 5, int monthlyOverviewMonths = 6)
        {
            var now = DateTime.UtcNow;

            // ── Current month range ──────────────────────────────────────────
            var thisMonthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var thisMonthEnd   = now;

            // ── Last month range ─────────────────────────────────────────────
            var lastMonthStart = thisMonthStart.AddMonths(-1);
            var lastMonthEnd   = thisMonthStart.AddTicks(-1);

            // ── All-time balance ─────────────────────────────────────────────
            var balance  = await GetNetBalanceAsync(userId, null, null);
            var monthly  = await GetMonthlyOverviewAsync(userId, monthlyOverviewMonths);
            var category = await GetCategoryBreakdownAsync(userId, null, null);
            var recent   = await GetRecentTransactionsAsync(userId, recentTransactionsCount);
            var totalTx  = await ActiveTransactions(userId).CountAsync();

            // ── Current month totals ─────────────────────────────────────────
            var thisMonthData = await ActiveTransactions(userId)
                .Where(t => t.TransactionDate >= thisMonthStart && t.TransactionDate <= thisMonthEnd)
                .GroupBy(t => t.Type)
                .Select(g => new { Type = g.Key, Total = g.Sum(t => t.Amount) })
                .ToListAsync();

            var thisIncome   = thisMonthData.FirstOrDefault(d => d.Type == TransactionType.Income)?.Total  ?? 0m;
            var thisExpenses = thisMonthData.FirstOrDefault(d => d.Type == TransactionType.Expense)?.Total ?? 0m;

            // ── Last month totals ────────────────────────────────────────────
            var lastMonthData = await ActiveTransactions(userId)
                .Where(t => t.TransactionDate >= lastMonthStart && t.TransactionDate <= lastMonthEnd)
                .GroupBy(t => t.Type)
                .Select(g => new { Type = g.Key, Total = g.Sum(t => t.Amount) })
                .ToListAsync();

            var lastIncome   = lastMonthData.FirstOrDefault(d => d.Type == TransactionType.Income)?.Total  ?? 0m;
            var lastExpenses = lastMonthData.FirstOrDefault(d => d.Type == TransactionType.Expense)?.Total ?? 0m;

            // ── Percentage Change ────────────────────────────────────────────
            static decimal PctChange(decimal current, decimal previous)
                => previous == 0 ? (current > 0 ? 100m : 0m)
                                 : Math.Round((current - previous) / previous * 100, 2);

            var pctChange = new PercentageChangeDto
            {
                IncomeChange      = PctChange(thisIncome,   lastIncome),
                ExpenseChange     = PctChange(thisExpenses, lastExpenses),
                NetBalanceChange  = PctChange(thisIncome - thisExpenses, lastIncome - lastExpenses),
            };

            // ── AI Budget Calculation ────────────────────────────────────────
            var userProfile = await _context.TbUserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
            var monthlyIncome = userProfile?.MonthlyIncome ?? 0m;

            var daysInMonth      = DateTime.DaysInMonth(now.Year, now.Month);
            var currentDay       = now.Day;
            var daysRemaining    = Math.Max(1, daysInMonth - currentDay + 1);

            // Budget that should have been available up to today (proportional)
            var proportionalBudgetSoFar = monthlyIncome / daysInMonth * currentDay;
            var remainingForToday       = proportionalBudgetSoFar - thisExpenses;

            // Safe daily spending for the rest of the month
            var safeDailySpending = monthlyIncome > 0
                ? Math.Max(0, (monthlyIncome - thisExpenses) / daysRemaining)
                : 0m;

            var isOverBudget = remainingForToday < 0;
            string warningMessage;
            if (monthlyIncome == 0)
                warningMessage = "لم يتم تحديد الراتب الشهري. يرجى تحديثه من صفحة الملف الشخصي.";
            else if (thisExpenses >= monthlyIncome)
                warningMessage = "لقد استهلكت كل رصيدك المتاح! يرجى مراجعة إنفاقك بعناية.";
            else if (isOverBudget)
                warningMessage = $"لقد تجاوزت ميزانية اليوم بمقدار {Math.Abs(remainingForToday):F2}. يُنصح بتأجيل المصاريف غير الضرورية.";
            else if (remainingForToday < safeDailySpending * 0.25m)
                warningMessage = "اقتربت من حد ميزانية اليوم. كن حذراً في إنفاقك.";
            else
                warningMessage = string.Empty;

            var aiBudget = new AIBudgetSummaryDto
            {
                SafeDailySpending  = Math.Round(safeDailySpending, 2),
                RemainingForToday  = Math.Round(remainingForToday, 2),
                SpentThisMonth     = Math.Round(thisExpenses, 2),
                MonthlyIncome      = monthlyIncome,
                IsOverBudget       = isOverBudget,
                DaysRemainingInMonth = daysRemaining,
                WarningMessage     = warningMessage,
            };

            return new DashboardSummaryDto
            {
                TotalIncome        = balance.TotalIncome,
                TotalExpenses      = balance.TotalExpenses,
                NetBalance         = balance.NetBalance,
                TotalTransactions  = totalTx,
                PercentageChange   = pctChange,
                AIBudget           = aiBudget,
                MonthlyOverview    = monthly,
                CategoryBreakdown  = category,
                RecentTransactions = recent,
            };
        }
    }
}
