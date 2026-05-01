using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BL.Dtos;

namespace BL.Contracts
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
        Task<Guid?> SuggestCategoryAsync(string description);
    }
}
