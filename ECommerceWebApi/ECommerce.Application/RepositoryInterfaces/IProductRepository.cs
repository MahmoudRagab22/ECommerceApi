using ECommerce.Application.Common;

namespace ECommerce.Application.RepositoryInterfaces
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<IReadOnlyList<Product>> GetAllWithCategoryAsync(PaginationFilteringSortingProductQueryParameters productQueryParameters);
        Task<Product?> GetByIdWithCategoryAsync(Guid id);
        Task<List<Product>> GetByIdsAsync(IEnumerable<Guid> ids);
    }
}
