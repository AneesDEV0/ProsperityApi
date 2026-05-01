using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using BL.Dtos;
using DAL.Context;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace BL.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public TransactionService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<TransactionResponseDto> CreateTransactionAsync(string userId, CreateTransactionDto dto)
        {
            var categoryExists = await _context.TbCategories.AnyAsync(c => c.Id == dto.CategoryId && c.CurrentState == 0);
            if (!categoryExists)
            {
                throw new ArgumentException("Invalid category selected.");
            }

            var transaction = _mapper.Map<TbTransaction>(dto);
            transaction.UserId = userId;

            await _context.TbTransactions.AddAsync(transaction);
            await _context.SaveChangesAsync();

            await _context.Entry(transaction).Reference(t => t.Category).LoadAsync();

            return _mapper.Map<TransactionResponseDto>(transaction);
        }

        public async Task<TransactionResponseDto> UpdateTransactionAsync(string userId, UpdateTransactionDto dto)
        {
            var transaction = await _context.TbTransactions
                .Include(t => t.Category)
                .FirstOrDefaultAsync(t => t.Id == dto.Id && t.UserId == userId);

            if (transaction == null)
            {
                return null;
            }

            if (transaction.CategoryId != dto.CategoryId)
            {
                var categoryExists = await _context.TbCategories.AnyAsync(c => c.Id == dto.CategoryId && c.CurrentState == 0);
                if (!categoryExists)
                {
                    throw new ArgumentException("Invalid category selected.");
                }
            }

            _mapper.Map(dto, transaction);

            _context.TbTransactions.Update(transaction);
            await _context.SaveChangesAsync();
            
            await _context.Entry(transaction).Reference(t => t.Category).LoadAsync();

            return _mapper.Map<TransactionResponseDto>(transaction);
        }

        public async Task<bool> DeleteTransactionAsync(string userId, Guid transactionId)
        {
            var transaction = await _context.TbTransactions
                .FirstOrDefaultAsync(t => t.Id == transactionId && t.UserId == userId);

            if (transaction == null)
            {
                return false;
            }

            // Using global soft delete convention: set CurrentState = 1 or use SoftDelete logic
            // Since BaseTable has CurrentState, we will set it to 1
            transaction.CurrentState = 1;
            
            _context.TbTransactions.Update(transaction);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<TransactionResponseDto>> GetTransactionsAsync(string userId, TransactionFilterDto filterDto)
        {
            var query = _context.TbTransactions
                .Include(t => t.Category)
                .Where(t => t.UserId == userId).AsQueryable();

            if (filterDto.StartDate.HasValue)
            {
                query = query.Where(t => t.TransactionDate >= filterDto.StartDate.Value);
            }

            if (filterDto.EndDate.HasValue)
            {
                query = query.Where(t => t.TransactionDate <= filterDto.EndDate.Value);
            }

            if (filterDto.CategoryId.HasValue)
            {
                query = query.Where(t => t.CategoryId == filterDto.CategoryId.Value);
            }

            if (filterDto.Type.HasValue)
            {
                query = query.Where(t => t.Type == filterDto.Type.Value);
            }

            if (!string.IsNullOrEmpty(filterDto.Keyword))
            {
                query = query.Where(t => 
                    (t.Description != null && t.Description.Contains(filterDto.Keyword)) || 
                    (t.Category != null && t.Category.Name.Contains(filterDto.Keyword))
                );
            }

            var transactions = await query.OrderByDescending(t => t.TransactionDate).ToListAsync();

            return _mapper.Map<IEnumerable<TransactionResponseDto>>(transactions);
        }
    }
}
