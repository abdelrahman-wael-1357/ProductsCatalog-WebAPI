namespace WebAPI_Project.Services
{
    public interface ICategoryService
    {
        Task<OperationResult<CategoryWithProductsNamesDTO>> GetCategoryWithProductsNamesAsync(int id, CancellationToken cancellationToken = default);
    }
}
