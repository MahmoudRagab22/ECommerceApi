using Asp.Versioning;
using ECommerce.Application.DTOs.Category;

namespace ECommerce.Api.Controllers.V1
{

    [ApiController]
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    public class CategoriesController : VersionControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var categories = await _categoryService.GetAllAsync();

            return Ok(categories);
        }

        [HttpGet("{id:guid}", Name="GetCategoryById")]
        public async Task<IActionResult> GetCategoryByIdAsync(Guid id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            return Ok(category);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] CreateCategoryDto createCategoryDto)
        {

            var createdCategory = await _categoryService.AddAsync(createCategoryDto);

            return CreatedAtRoute(
                "GetCategoryById",
                new {id = createdCategory.Id},
                createdCategory);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateAsync([FromRoute] Guid id, [FromBody] UpdateCategoryDto updateCategoryDto)
        {
            
            await _categoryService.UpdateAsync(id, updateCategoryDto);

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] Guid id)
        {
            await _categoryService.DeleteAsync(id);

            return NoContent();
        }
    }
}
