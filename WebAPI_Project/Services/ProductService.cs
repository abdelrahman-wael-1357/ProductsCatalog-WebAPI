using WebAPI_Project.ResultPatterns;

namespace WebAPI_Project.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        // Private Static Mapping Methods
        private static ProductDTO MapProductToProductDTO(Product product)
        {
            return new ProductDTO
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                Quantity = product.Quantity,
                CategoryId = product.CategoryId
            };
        }
        private static Product MapCreateProductDTOToProduct(CreateProductDTO createProductDTO)
        {
            return new Product
            {
                Name = createProductDTO.Name,
                Price = createProductDTO.Price,
                Description = createProductDTO.Description,
                Quantity = createProductDTO.Quantity ?? 0,
                CategoryId = createProductDTO.CategoryId
            };
        }
        private static Product MapUpdateProductDTOToProduct(UpdateProductDTO updateProductDTO)
        {
            return new Product
            {
                Name = updateProductDTO.Name,
                Price = updateProductDTO.Price,
                Description = updateProductDTO.Description,
                Quantity = updateProductDTO.Quantity ?? 0,
                CategoryId = updateProductDTO.CategoryId
            };
        }

        // Public Methods (Implementation of IProductService)
        public async Task<OperationResult<ProductDTO>> CreateAsync(CreateProductDTO createProductDTO, CancellationToken cancellationToken = default)
        {
            // Check if the category exists if a CategoryId is provided
            if (createProductDTO.CategoryId.HasValue)
            {
                if(!await _categoryRepository.ExistsAsync(createProductDTO.CategoryId.Value, cancellationToken))
                {
                    return OperationResult<ProductDTO>.Failure(ErrorType.BadRequest, $"Category with ID '{createProductDTO.CategoryId.Value}' not found");
                }
            }
            // If the category exists or if no CategoryId is provided, proceed to create the product
            Product product = MapCreateProductDTOToProduct(createProductDTO);

            await _productRepository.CreateAsync(product, cancellationToken);

            return OperationResult<ProductDTO>.Success(MapProductToProductDTO(product));
        }
        public async Task<OperationResult> UpdateAsync(int id, UpdateProductDTO updateProductDTO, CancellationToken cancellationToken = default)
        {
            // Check if the category exists if a CategoryId is provided
            if (updateProductDTO.CategoryId.HasValue)
            {
                if (!await _categoryRepository.ExistsAsync(updateProductDTO.CategoryId.Value, cancellationToken))
                {
                    return OperationResult.Failure(ErrorType.BadRequest, $"Category with ID '{updateProductDTO.CategoryId.Value}' not found");
                }
            }
            // If the category exists or if no CategoryId is provided, proceed to create the product
            Product product = MapUpdateProductDTOToProduct(updateProductDTO);

            if (!await _productRepository.UpdateAsync(id, product, cancellationToken))
            {
                return OperationResult.Failure(ErrorType.NotFound, $"Product with ID '{id}' not found");
            }

            return OperationResult.Success();
        }
        public async Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            if (!await _productRepository.DeleteAsync(id, cancellationToken))
            {
                return OperationResult.Failure(ErrorType.NotFound, $"Product with ID '{id}' not found");
            }

            return OperationResult.Success();
        }
        public async Task<OperationResult<ProductDTO>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Product? product = await _productRepository.GetByIdAsync(id, cancellationToken);
            if (product == null)
            {
                return OperationResult<ProductDTO>.Failure(ErrorType.NotFound, $"Product with ID '{id}' not found");
            }

            return OperationResult<ProductDTO>.Success(MapProductToProductDTO(product));
        }
        public async Task<OperationResult<List<ProductDTO>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            List<Product> products = await _productRepository.GetAllAsync(cancellationToken);

            List<ProductDTO> productDTOs = 
                products.Select(product => MapProductToProductDTO(product)).ToList();

            return OperationResult<List<ProductDTO>>.Success(productDTOs);
        }
        public async Task<OperationResult<List<ProductDTO>>> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return OperationResult<List<ProductDTO>>.Failure(ErrorType.BadRequest, "Name cannot be null, empty, or whitespace.");
            }

            var products = await _productRepository.GetByNameAsync(name, cancellationToken);
            return OperationResult<List<ProductDTO>>
                .Success(products.Select(product => MapProductToProductDTO(product)).ToList());
        }
    }
}
