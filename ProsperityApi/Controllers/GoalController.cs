using BL.Contracts;
using BL.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Swashbuckle.AspNetCore.Annotations;

namespace ProsperityApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GoalController : ControllerBase
    {
        private readonly IGoalService _goalService;

        public GoalController(IGoalService goalService)
        {
            _goalService = goalService;
        }

        // ─────────────────────────────────────────────────────────────
        // Helpers
        // ─────────────────────────────────────────────────────────────

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        // ─────────────────────────────────────────────────────────────
        // POST api/goal  — Create a saving goal
        // ─────────────────────────────────────────────────────────────

        /// <summary>Create a new financial saving goal.</summary>
        [SwaggerOperation(Summary = "Create a Saving Goal", Description = "Sets up a new target goal for the user, specifying target amount, current amount, and chronological deadlines.")]
        [HttpPost]
        public async Task<IActionResult> CreateGoal([FromBody] CreateGoalDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _goalService.CreateGoalAsync(userId, dto);
            return CreatedAtAction(nameof(GetGoals), new { }, result);
        }

        // ─────────────────────────────────────────────────────────────
        // PUT api/goal/{id}  — Update a goal
        // ─────────────────────────────────────────────────────────────

        /// <summary>Update an existing goal's parameters.</summary>
        [SwaggerOperation(Summary = "Update Goal", Description = "Modifies fields like target amount or deadlines. Only accessible if the user owns the goal.")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateGoal(Guid id, [FromBody] UpdateGoalDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID mismatch between URL and request body.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _goalService.UpdateGoalAsync(userId, dto);
            if (result == null)
                return NotFound("Goal not found or you do not have permission to update it.");

            return Ok(result);
        }

        // ─────────────────────────────────────────────────────────────
        // DELETE api/goal/{id}  — Soft-delete a goal
        // ─────────────────────────────────────────────────────────────

        /// <summary>Delete a specific goal.</summary>
        [SwaggerOperation(Summary = "Delete a Goal", Description = "Removes the goal from the user's active goals list.")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteGoal(Guid id)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var success = await _goalService.DeleteGoalAsync(userId, id);
            if (!success)
                return NotFound("Goal not found or you do not have permission to delete it.");

            return NoContent();
        }

        // ─────────────────────────────────────────────────────────────
        // GET api/goal  — All goals for the authenticated user
        // ─────────────────────────────────────────────────────────────

        /// <summary>Get all goals for the user.</summary>
        [SwaggerOperation(Summary = "Get All Goals", Description = "Returns an array of all active goals associated with the currently authenticated user.")]
        [HttpGet]
        public async Task<IActionResult> GetGoals()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var goals = await _goalService.GetGoalsAsync(userId);
            return Ok(goals);
        }

        // ─────────────────────────────────────────────────────────────
        // GET api/goal/{id}/progress  — Progress for a single goal
        // ─────────────────────────────────────────────────────────────

        /// <summary>Get a detailed progress report on a single goal.</summary>
        [SwaggerOperation(Summary = "Get Goal Progress", Description = "Calculates percentage completed and remaining amounts strictly for one goal.")]
        [HttpGet("{id:guid}/progress")]
        public async Task<IActionResult> GetGoalProgress(Guid id)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var progress = await _goalService.GetGoalProgressAsync(userId, id);
            if (progress == null)
                return NotFound("Goal not found or you do not have permission to view it.");

            return Ok(progress);
        }

        // ─────────────────────────────────────────────────────────────
        // GET api/goal/{id}/remaining  — Remaining amount
        // ─────────────────────────────────────────────────────────────

        /// <summary>Get remaining balance required to complete a goal.</summary>
        [SwaggerOperation(Summary = "Get Remaining Amount", Description = "Quick endpoint to just check how much money is left until the goal is finished.")]
        [HttpGet("{id:guid}/remaining")]
        public async Task<IActionResult> GetRemainingAmount(Guid id)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var progress = await _goalService.GetGoalProgressAsync(userId, id);
            if (progress == null)
                return NotFound("Goal not found or you do not have permission to view it.");

            return Ok(new { RemainingAmount = progress.RemainingAmount, IsCompleted = progress.IsCompleted });
        }

        // ─────────────────────────────────────────────────────────────
        // GET api/goal/{id}/estimate  — Time estimate to reach goal
        // ─────────────────────────────────────────────────────────────

        /// <summary>Get an estimate of time required to finish a goal.</summary>
        [SwaggerOperation(Summary = "Estimate Time to Goal", Description = "Analyzes current savings velocity and provides an estimated completion date/duration.")]
        [HttpGet("{id:guid}/estimate")]
        public async Task<IActionResult> EstimateTimeToGoal(Guid id)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var estimate = await _goalService.EstimateTimeToGoalAsync(userId, id);
            if (estimate == null)
                return NotFound("Goal not found or you do not have permission to view it.");

            return Ok(estimate);
        }
    }
}
