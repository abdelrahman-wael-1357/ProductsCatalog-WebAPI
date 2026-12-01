namespace WebAPI_Project.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ITIContext _context;
        public ProductRepository(ITIContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Products.AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<List<Product>> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            return await _context.Products.AsNoTracking().Where(p => p.Name.Contains(name)).ToListAsync(cancellationToken);
        }

        public async Task<Product> CreateAsync(Product product, CancellationToken cancellationToken = default)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync(cancellationToken);
            return product;
        }

        public async Task<bool> UpdateAsync(int id, Product product, CancellationToken cancellationToken = default)
        {
            Product? productFromDb = await _context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

            if(productFromDb == null)
            {
                return false;
            }

            productFromDb.Name = product.Name;
            productFromDb.Price = product.Price;
            productFromDb.Description = product.Description;
            productFromDb.Quantity = product.Quantity;
            productFromDb.CategoryId = product.CategoryId;

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            Product? productFromDb = await _context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

            if(productFromDb == null)
            {
                return false;
            }

            _context.Products.Remove(productFromDb);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
