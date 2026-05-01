using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using BL.Dtos;
using BL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace ProsperityApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        /// <summary>Record a new transaction.</summary>
        [SwaggerOperation(Summary = "Create Transaction", Description = "Log a new income or expense transaction along with its associated category.")]
        [HttpPost]
        public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var result = await _transactionService.CreateTransactionAsync(userId, dto);
            return Ok(result);
        }

        /// <summary>Update an existing transaction.</summary>
        [SwaggerOperation(Summary = "Update Transaction", Description = "Modify details of a previous transaction, such as amount, date, or category.")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTransaction(Guid id, [FromBody] UpdateTransactionDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest("ID mismatch in URL and DTO.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var result = await _transactionService.UpdateTransactionAsync(userId, dto);
            if (result == null)
            {
                return NotFound("Transaction not found or you don't have permission to update it.");
            }

            return Ok(result);
        }

        /// <summary>Delete a transaction.</summary>
        [SwaggerOperation(Summary = "Delete Transaction", Description = "Permanently removes a specific transaction record.")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var success = await _transactionService.DeleteTransactionAsync(userId, id);
            if (!success)
            {
                return NotFound("Transaction not found or you don't have permission to delete it.");
            }

            return NoContent();
        }

        /// <summary>Retrieve user transactions with optional filtering.</summary>
        [SwaggerOperation(Summary = "Get Transactions", Description = "Fetch a list of transactions. Supports filtering via query parameters (date range, category, type).")]
        [HttpGet]
        public async Task<IActionResult> GetTransactions([FromQuery] TransactionFilterDto filterDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var transactions = await _transactionService.GetTransactionsAsync(userId, filterDto);
            return Ok(transactions);
        }
    }
}
