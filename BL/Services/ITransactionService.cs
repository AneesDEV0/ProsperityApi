using System.Collections.Generic;
using System.Threading.Tasks;
using BL.Dtos;

namespace BL.Services
{
    public interface ITransactionService
    {
        Task<TransactionResponseDto> CreateTransactionAsync(string userId, CreateTransactionDto dto);
        Task<TransactionResponseDto> UpdateTransactionAsync(string userId, UpdateTransactionDto dto);
        Task<bool> DeleteTransactionAsync(string userId, Guid transactionId);
        Task<IEnumerable<TransactionResponseDto>> GetTransactionsAsync(string userId, TransactionFilterDto filterDto);
    }
}
