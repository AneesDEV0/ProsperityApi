using BL.Contracts;
using BL.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;

namespace ProsperityApi.Controllers
{
    [Route("api/savings")]
    [ApiController]
    [Authorize]
    [Produces("application/json")]
    public class SavingsController : ControllerBase
    {
        private readonly IUserProfileService _userProfileService;

        public SavingsController(IUserProfileService userProfileService)
        {
            _userProfileService = userProfileService;
        }

        private string GetUserId() =>
            User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        /// <summary>Get the user's savings summary for the current month and all time.</summary>
        /// <remarks>
        /// Calculates the monthly savings target using the formula:
        /// **monthlyTarget = monthlyIncome × savingRate / 100**
        ///
        /// Example response:
        /// ```json
        /// {
        ///   "totalSavings": 1500.00,
        ///   "monthlyTarget": 500.00,
        ///   "currentMonthSaved": 300.00,
        ///   "remainingForMonth": 200.00,
        ///   "savingRate": 20,
        ///   "monthlyIncome": 2500.00,
        ///   "monthsRecorded": 3
        /// }
        /// ```
        /// </remarks>
        [SwaggerOperation(
            Summary = "Get Savings Summary",
            Description = "Returns total savings, monthly target (income × saving rate), amount saved this month, and remaining amount needed to hit the target.")]
        [SwaggerResponse(200, "Savings summary retrieved successfully.", typeof(SavingsSummaryDto))]
        [SwaggerResponse(401, "Unauthorized — JWT token is missing or invalid.")]
        [HttpGet("summary")]
        [ProducesResponseType(typeof(SavingsSummaryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetSummary()
        {
            var userId = GetUserId();
            var summary = await _userProfileService.GetSavingsSummaryAsync(userId);
            return Ok(summary);
        }

        /// <summary>Record a savings deposit into the savings box.</summary>
        /// <remarks>
        /// Creates a savings-typed transaction that contributes to the monthly savings target.
        /// Each deposit is stored permanently and counted toward the cumulative total.
        ///
        /// Example request body:
        /// ```json
        /// {
        ///   "amount": 200.00,
        ///   "description": "June savings",
        ///   "date": "2026-06-01T00:00:00Z"
        /// }
        /// ```
        /// </remarks>
        [SwaggerOperation(
            Summary = "Add Savings Deposit",
            Description = "Creates a savings-typed transaction. Returns a confirmation message and the updated savings summary.")]
        [SwaggerResponse(200, "Deposit recorded — returns updated summary.", typeof(object))]
        [SwaggerResponse(400, "Validation error — amount is missing or invalid.")]
        [SwaggerResponse(401, "Unauthorized — JWT token is missing or invalid.")]
        [SwaggerResponse(500, "Server error — deposit could not be saved.")]
        [HttpPost("deposit")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Deposit([FromBody] AddSavingsDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = GetUserId();
            var result = await _userProfileService.AddSavingsDepositAsync(userId, dto);

            if (!result)
                return StatusCode(500, new { message = "Failed to record savings deposit." });

            // Return the updated summary immediately so the frontend can refresh
            var summary = await _userProfileService.GetSavingsSummaryAsync(userId);
            return Ok(new { message = "Savings deposit recorded successfully.", summary });
        }
    }
}
