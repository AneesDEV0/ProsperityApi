using System;
using Domain;

namespace BL.Dtos
{
    public class TransactionFilterDto
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Guid? CategoryId { get; set; }
        public string? Keyword { get; set; }
        public TransactionType? Type { get; set; }
    }
}
