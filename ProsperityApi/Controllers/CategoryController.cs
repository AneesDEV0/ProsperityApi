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
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        /// <summary>Get all system categories.</summary>
        [SwaggerOperation(Summary = "Get All Categories", Description = "Retrieves a flattened list of all categories defined in the system. Use this to populate dropdowns or selectors in the frontend.")]
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return Ok(categories);
        }

        /// <summary>Suggest a category internally by AI/matching text.</summary>
        [SwaggerOperation(Summary = "Suggest a Category", Description = "Provides an automatic suggestion of a CategoryId based on a string description provided by the user.")]
        [HttpGet("suggest")]
        public async Task<IActionResult> SuggestCategory([FromQuery] string description)
        {
            var suggestedId = await _categoryService.SuggestCategoryAsync(description);
            if (suggestedId.HasValue)
            {
                return Ok(new { suggestedCategoryId = suggestedId.Value });
            }

            return Ok(new { suggestedCategoryId = (System.Guid?)null });
        }
    }
}
