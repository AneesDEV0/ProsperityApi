using BL.Contracts;
using BL.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Swashbuckle.AspNetCore.Annotations;

namespace ProsperityApi.Controllers
{
    [Route("api/user-profile")]
    [ApiController]
    [Authorize]
    public class UserProfileController : ControllerBase
    {
        private readonly IUserProfileService _userProfileService;

        public UserProfileController(IUserProfileService userProfileService)
        {
            _userProfileService = userProfileService;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub) 
                ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        /// <summary>Retrieve the current user's complete profile.</summary>
        [SwaggerOperation(Summary = "Get User Profile", Description = "Gets all profile details including onboarding state, preferred currency, financial goal type, and monthly income.")]
        [HttpGet]
        public async Task<IActionResult> GetUserProfile()
        {
            var userId = GetUserId();
            var profile = await _userProfileService.GetUserProfileAsync(userId);
            return Ok(profile);
        }

        /// <summary>Set or update the user's monthly income explicitly.</summary>
        [SwaggerOperation(Summary = "Save Monthly Income", Description = "Usually called during the onboarding steps to set up the baseline monthly tracking.")]
        [HttpPost("monthly-income")]
        public async Task<IActionResult> SaveMonthlyIncome([FromBody] UpdateMonthlyIncomeDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = GetUserId();
            var result = await _userProfileService.UpdateMonthlyIncomeAsync(userId, dto);
            if (result) return Ok(new { message = "Monthly income saved successfully." });

            return StatusCode(500, new { message = "Failed to save monthly income." });
        }

        /// <summary>Define the user's primary financial goal focus.</summary>
        [SwaggerOperation(Summary = "Save Financial Goal Type", Description = "Usually called during the onboarding steps. Defines what the user focuses on (e.g., getting out of debt, saving).")]
        [HttpPost("financial-goal-type")]
        public async Task<IActionResult> SaveFinancialGoalType([FromBody] UpdateFinancialGoalTypeDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = GetUserId();
            var result = await _userProfileService.UpdateFinancialGoalTypeAsync(userId, dto);
            if (result) return Ok(new { message = "Financial goal type saved successfully." });

            return StatusCode(500, new { message = "Failed to save financial goal type." });
        }

        /// <summary>Save user currency preferences.</summary>
        [SwaggerOperation(Summary = "Save Preferred Currency", Description = "Updates the base currency the dashboard calculations and visual representations should use.")]
        [HttpPost("preferred-currency")]
        public async Task<IActionResult> SavePreferredCurrency([FromBody] UpdatePreferredCurrencyDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = GetUserId();
            var result = await _userProfileService.UpdatePreferredCurrencyAsync(userId, dto);
            if (result) return Ok(new { message = "Preferred currency saved successfully." });

            return StatusCode(500, new { message = "Failed to save preferred currency." });
        }

        /// <summary>Update various generic profile attributes.</summary>
        [SwaggerOperation(Summary = "Update Complete Profile", Description = "Pipes through multiple updates to the profile at once.")]
        [HttpPut]
        public async Task<IActionResult> UpdateUserProfile([FromBody] UpdateUserProfileDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = GetUserId();
            var result = await _userProfileService.UpdateUserProfileAsync(userId, dto);
            if (result) return Ok(new { message = "User profile updated successfully." });

            return StatusCode(500, new { message = "Failed to update user profile." });
        }

        /// <summary>Set how much of their income the user wants to save each month.</summary>
        [SwaggerOperation(
            Summary = "Set Saving Rate",
            Description = "Defines the percentage of monthly income the user wants to save (0–100). " +
                          "This rate is used by the savings summary to calculate the monthly target.")]
        [HttpPost("saving-rate")]
        public async Task<IActionResult> SaveSavingRate([FromBody] UpdateSavingRateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = GetUserId();
            var result = await _userProfileService.UpdateSavingRateAsync(userId, dto);
            if (result) return Ok(new { message = "Saving rate updated successfully.", savingRate = dto.SavingRate });

            return StatusCode(500, new { message = "Failed to update saving rate." });
        }
    }
}
