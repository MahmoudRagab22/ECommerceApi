using ECommerce.Application.Common;
using ECommerce.Application.DTOs;
using ECommerce.Application.DTOs.Product;

namespace ECommerce.Application.ServiceInterfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<IEnumerable<ProductDto>> GetAllWithCategoryAsync(PaginationFilteringSortingProductQueryParameters productQueryParameters);
        Task<ProductDto> GetByIdAsync(Guid id);
        Task<ProductDto> GetByIdWithCategoryAsync(Guid id);
        Task<ProductDto> AddAsync(CreateProductDto createProductDto, FileUploadDto? imageFile);
        Task<ProductDto> UpdateAsync(Guid id, UpdateProductDto product, FileUploadDto? imageFile);
        Task DeleteAsync(Guid id);
    }
}
