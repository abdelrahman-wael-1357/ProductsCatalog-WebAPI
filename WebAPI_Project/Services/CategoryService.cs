namespace WebAPI_Project.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        private static CategoryWithProductsNamesDTO MapCategoryToCategoryWithProductsNamesDTO(Category category)
        {
            return new CategoryWithProductsNamesDTO
            {
                Id = category.Id,
                Name = category.Name,
                ProductsNames = category.Products.Select(p => p.Name).ToList()
            };
        }


        public async Task<OperationResult<CategoryWithProductsNamesDTO>> GetCategoryWithProductsNamesAsync(int id, CancellationToken cancellationToken = default)
        {
            Category? category = await _categoryRepository.GetCategoryWithProductsNamesAsync(id, cancellationToken);
            if (category == null)
            {
                return OperationResult<CategoryWithProductsNamesDTO>.Failure(ErrorType.NotFound, $"Category with id {id} not found.");
            }

            return OperationResult<CategoryWithProductsNamesDTO>
                .Success(MapCategoryToCategoryWithProductsNamesDTO(category));
        }
    }
}
