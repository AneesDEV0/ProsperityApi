using System;
using System.Security.Claims;
using System.Threading.Tasks;
using BL.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace ProsperityApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        // ─── Helper ──────────────────────────────────────────────────────────────

        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        // ─── Total Income ─────────────────────────────────────────────────────────

        /// <summary>Calculate total income for the authenticated user.</summary>
        [SwaggerOperation(
            Summary = "Get Total Income",
            Description = "Calculates the total income for the authenticated user within an optional date range. Useful for showing a high-level income summary on the frontend dashboard."
        )]
        [HttpGet("income")]
        public async Task<IActionResult> GetTotalIncome(
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _dashboardService.GetTotalIncomeAsync(userId, startDate, endDate);
            return Ok(result);
        }

        // ─── Total Expenses ───────────────────────────────────────────────────────

        /// <summary>Calculate total expenses for the authenticated user.</summary>
        [HttpGet("expenses")]
        public async Task<IActionResult> GetTotalExpenses(
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _dashboardService.GetTotalExpensesAsync(userId, startDate, endDate);
            return Ok(result);
        }

        // ─── Net Balance ──────────────────────────────────────────────────────────

        /// <summary>Calculate net balance (income minus expenses) for the authenticated user.</summary>
        [HttpGet("balance")]
        public async Task<IActionResult> GetNetBalance(
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _dashboardService.GetNetBalanceAsync(userId, startDate, endDate);
            return Ok(result);
        }

        // ─── Monthly Spending Overview ────────────────────────────────────────────

        /// <summary>Get monthly income/expense overview for the last N months (default 6).</summary>
        [HttpGet("monthly-overview")]
        public async Task<IActionResult> GetMonthlyOverview([FromQuery] int months = 6)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            if (months < 1 || months > 24)
                return BadRequest("'months' must be between 1 and 24.");

            var result = await _dashboardService.GetMonthlyOverviewAsync(userId, months);
            return Ok(result);
        }

        // ─── Category Spending Breakdown ──────────────────────────────────────────

        /// <summary>Get expense breakdown by category for the authenticated user.</summary>
        [HttpGet("category-breakdown")]
        public async Task<IActionResult> GetCategoryBreakdown(
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _dashboardService.GetCategoryBreakdownAsync(userId, startDate, endDate);
            return Ok(result);
        }

        // ─── Recent Transactions ──────────────────────────────────────────────────

        /// <summary>Get the most recent transactions for the authenticated user (default 10).</summary>
        [HttpGet("recent-transactions")]
        public async Task<IActionResult> GetRecentTransactions([FromQuery] int count = 10)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            if (count < 1 || count > 100)
                return BadRequest("'count' must be between 1 and 100.");

            var result = await _dashboardService.GetRecentTransactionsAsync(userId, count);
            return Ok(result);
        }

        // ─── Full Dashboard Summary ───────────────────────────────────────────────

        /// <summary>Get a combined financial summary for the dashboard.</summary>
        [SwaggerOperation(
            Summary = "Get Full Dashboard Summary",
            Description = "Retrieves a comprehensive payload containing income, expenses, net balance, monthly overview, and recent transactions. **Highly recommended** for the main dashboard view to minimize API calls."
        )]
        [HttpGet("summary")]
        public async Task<IActionResult> GetDashboardSummary(
            [FromQuery] int recentCount = 5,
            [FromQuery] int months = 6)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            if (months < 1 || months > 24)
                return BadRequest("'months' must be between 1 and 24.");

            if (recentCount < 1 || recentCount > 50)
                return BadRequest("'recentCount' must be between 1 and 50.");

            var result = await _dashboardService.GetDashboardSummaryAsync(userId, recentCount, months);
            return Ok(result);
        }
    }
}
