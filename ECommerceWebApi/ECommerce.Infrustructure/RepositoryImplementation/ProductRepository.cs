using ECommerce.Application.Enums;
using ECommerce.Application.Common;

namespace ECommerce.Infrustructure.RepositoryImplementation
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        private readonly ECommerceDbContext _db;
        public ProductRepository(ECommerceDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<IReadOnlyList<Product>> GetAllWithCategoryAsync(PaginationFilteringSortingProductQueryParameters query)
        {

            IQueryable<Product> products = _db.Products.Include(p => p.Category).AsNoTracking();

           //Filtering
           if(!string.IsNullOrWhiteSpace(query.FilterQuery) && query.FilterOn.HasValue)
           {
                products = query.FilterOn switch
                {
                    ProductFilterOn.Name =>
                       products.Where(p =>
                           EF.Functions.Like(p.Name, $"%{query.FilterQuery}%")),

                    ProductFilterOn.Category =>
                        products.Where(p =>
                            EF.Functions.Like(p.Category.Name, $"%{query.FilterQuery}%")),

                    _ => products
                };
            }

            //Sorting
            if (query.SortBy.HasValue)
            {
                products = query.SortBy switch
                {
                    ProductSortBy.Price =>
                        query.Direction == SortDirection.Asc
                            ? products.OrderBy(p => p.Price)
                            : products.OrderByDescending(p => p.Price),

                    ProductSortBy.Name =>
                        query.Direction == SortDirection.Asc
                            ? products.OrderBy(p => p.Name)
                            : products.OrderByDescending(p => p.Name),

                    _ => products
                };
            }

            //Pagination
            var skipResults = (query.PageNumber - 1) * query.PageSize;

            return await products.Skip(skipResults).Take(query.PageSize).ToListAsync();
        }

        public async Task<Product?> GetByIdWithCategoryAsync(Guid id)
        {

            return await _db.Products
                              .Include(p => p.Category)
                              .AsNoTracking()
                              .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Product>> GetByIdsAsync(IEnumerable<Guid> ids)
        {
            return await _db.Products
                .Where(p => ids.Contains(p.Id))
                .ToListAsync();
        }
    }
}
