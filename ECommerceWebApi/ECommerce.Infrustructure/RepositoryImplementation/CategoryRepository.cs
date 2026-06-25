namespace ECommerce.Infrustructure.RepositoryImplementation
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        private readonly ECommerceDbContext _db;

        public CategoryRepository(ECommerceDbContext db) : base(db)
        {
            _db = db;
        }
    }
}
