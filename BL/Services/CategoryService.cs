using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using BL.Contracts;
using BL.Dtos;
using DAL.Context;
using Microsoft.EntityFrameworkCore;

namespace BL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CategoryService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _context.TbCategories
                .Where(c => c.CurrentState == 0)
                .OrderByDescending(c => c.IsDefault)
                .ThenBy(c => c.Name)
                .ToListAsync();

            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
        }

        public async Task<Guid?> SuggestCategoryAsync(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                return null;

            description = description.ToLowerInvariant();

            // Very basic hardcoded keyword map matching the seeded DbContext default categories
            // Seeded Ids:
            // Food & Dining: 11111111-...
            // Housing: 22222222-...
            // Transportation: 33333333-...
            // Utilities: 44444444-...
            // Entertainment: 55555555-...
            // Salary: 66666666-...

            if (description.Contains("uber") || description.Contains("lyft") || description.Contains("bus") || description.Contains("train") || description.Contains("gas"))
                return Guid.Parse("33333333-3333-3333-3333-333333333333");

            if (description.Contains("grocery") || description.Contains("restaurant") || description.Contains("food") || description.Contains("coffee"))
                return Guid.Parse("11111111-1111-1111-1111-111111111111");

            if (description.Contains("rent") || description.Contains("mortgage") || description.Contains("housing"))
                return Guid.Parse("22222222-2222-2222-2222-222222222222");

            if (description.Contains("electric") || description.Contains("water") || description.Contains("internet") || description.Contains("bill"))
                return Guid.Parse("44444444-4444-4444-4444-444444444444");

            if (description.Contains("movie") || description.Contains("game") || description.Contains("subscription") || description.Contains("netflix"))
                return Guid.Parse("55555555-5555-5555-5555-555555555555");
                
            if (description.Contains("salary") || description.Contains("paycheck") || description.Contains("راتب"))
                return Guid.Parse("66666666-6666-6666-6666-666666666666");

            if (description.Contains("shop") || description.Contains("grocery") || description.Contains("تسوق") || description.Contains("بقالة") || description.Contains("مشتريات"))
                return Guid.Parse("77777777-7777-7777-7777-777777777777");

            if (description.Contains("freelance") || description.Contains("project") || description.Contains("عمل حر"))
                return Guid.Parse("88888888-8888-8888-8888-888888888888");

            if (description.Contains("bonus") || description.Contains("gift") || description.Contains("مكافأة") || description.Contains("هدية"))
                return Guid.Parse("99999999-9999-9999-9999-999999999999");

            if (description.Contains("invest") || description.Contains("stock") || description.Contains("استثمار"))
                return Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

            return null;
        }
    }
}
