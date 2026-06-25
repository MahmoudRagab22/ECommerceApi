using ECommerce.Application.DTOs.Category;

namespace ECommerce.Application.ServiceInterfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllAsync();
        Task<CategoryDto> GetByIdAsync(Guid id);
        Task<CategoryDto> AddAsync(CreateCategoryDto createCategoryDto);
        Task UpdateAsync(Guid id, UpdateCategoryDto updateCategoryDto);
        Task DeleteAsync(Guid id);
    }
}
