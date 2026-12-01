using WebAPI_Project.ResultPatterns;

namespace WebAPI_Project.Services
{
    public interface IProductService
    {
        Task<OperationResult<ProductDTO>> CreateAsync(CreateProductDTO createProductDTO, CancellationToken cancellationToken = default);
        Task<OperationResult> UpdateAsync(int id, UpdateProductDTO updateProductDTO, CancellationToken cancellationToken = default);
        Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<OperationResult<ProductDTO>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<OperationResult<List<ProductDTO>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<OperationResult<List<ProductDTO>>> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    }
}
