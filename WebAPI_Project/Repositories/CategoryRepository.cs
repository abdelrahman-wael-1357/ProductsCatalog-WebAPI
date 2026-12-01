namespace WebAPI_Project.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ITIContext _context;

        public CategoryRepository(ITIContext context)
        {
            _context = context;
        }
        public async Task<Category?> GetCategoryWithProductsNamesAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Categories.AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new Category
                {
                    Id = c.Id,
                    Name = c.Name,
                    Products = c.Products.Select(p => new Product
                    {
                        Id = p.Id,
                        Name = p.Name
                    }).ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Categories.AnyAsync(c => c.Id == id, cancellationToken);
        }
    }
}
