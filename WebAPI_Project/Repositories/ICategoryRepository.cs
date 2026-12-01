namespace WebAPI_Project.Repositories
{
    public interface ICategoryRepository
    {
        Task<Category?> GetCategoryWithProductsNamesAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    }
}
