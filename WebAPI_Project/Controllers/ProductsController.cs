using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: api/Products
        [HttpGet]
        public async Task<ActionResult<GeneralResponse>> GetAll(CancellationToken cancellationToken)
        {
            GeneralResponse generalResponse = new GeneralResponse();

            var operation = await _productService.GetAllAsync(cancellationToken);
            generalResponse.Data = operation.Data;
            generalResponse.IsSuccess = operation.IsSuccess;

            return Ok(generalResponse);
        }

        // GET: api/Products/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GeneralResponse>> GetById(int id, CancellationToken cancellationToken)
        {
            GeneralResponse generalResponse = new GeneralResponse();

            if (!ModelState.IsValid)
            {
                generalResponse.IsSuccess = false;
                generalResponse.Data = ModelState;
                return BadRequest(generalResponse);
            }

            var operationResult = await _productService.GetByIdAsync(id, cancellationToken);
            generalResponse.IsSuccess = operationResult.IsSuccess;

            if (!operationResult.IsSuccess)
            {
                generalResponse.Data = operationResult.ErrorMessage;

                if (operationResult.ErrorType == ErrorType.NotFound)
                {
                    // Product not found
                    return NotFound(generalResponse);

                }
                else
                {
                    // Unknown ErrorType (Unchecked ErrorType)
                    return StatusCode(StatusCodes.Status500InternalServerError, generalResponse);
                }
            }

            generalResponse.Data = operationResult.Data;
            return Ok(generalResponse);
        }

        // GET: api/Products/search?name=nor
        [HttpGet("search")]
        public async Task<ActionResult<GeneralResponse>> GetByName([FromQuery] string name, CancellationToken cancellationToken)
        {
            GeneralResponse generalResponse = new GeneralResponse();

            if (!ModelState.IsValid)
            {
                generalResponse.IsSuccess = false;
                generalResponse.Data = ModelState;
                return BadRequest(generalResponse);
            }

            var operationResult = await _productService.GetByNameAsync(name, cancellationToken);
            generalResponse.IsSuccess = operationResult.IsSuccess;

            if(!operationResult.IsSuccess)
            {
                generalResponse.Data = operationResult.ErrorMessage;
                if (operationResult.ErrorType == ErrorType.BadRequest)
                {
                    // Invalid search name parameter
                    return BadRequest(generalResponse);
                }
                else
                {
                    // Unknown ErrorType (Unchecked ErrorType)
                    return StatusCode(StatusCodes.Status500InternalServerError, generalResponse);
                }
            }
            generalResponse.Data = operationResult.Data;

            return Ok(generalResponse);
        }

        // POST: api/Products
        [HttpPost]
        public async Task<ActionResult<GeneralResponse>> Create(CreateProductDTO createProductDTO, CancellationToken cancellationToken)
        {
            GeneralResponse generalResponse = new GeneralResponse();
            
            if (!ModelState.IsValid)
            {
                generalResponse.IsSuccess = false;
                generalResponse.Data = ModelState;
                return BadRequest(generalResponse);
            }
            
            var operationResult = await _productService.CreateAsync(createProductDTO, cancellationToken);
            generalResponse.IsSuccess = operationResult.IsSuccess;
            
            if(!operationResult.IsSuccess) 
            {
                generalResponse.Data = operationResult.ErrorMessage;

                if (operationResult.ErrorType == ErrorType.BadRequest)
                {
                    // Category not found
                    return BadRequest(generalResponse);
                }
                else
                {
                    // Unknown ErrorType (Unchecked ErrorType)
                    return StatusCode(StatusCodes.Status500InternalServerError, generalResponse);
                }
            }

            generalResponse.Data = operationResult.Data;
            return CreatedAtAction(nameof(GetById),
                                   new { id = operationResult.Data?.Id },
                                   generalResponse);
        }

        // Put: api/Products/5
        [HttpPut("{id:int}")]
        public async Task<ActionResult<GeneralResponse>> Update(int id, UpdateProductDTO updateProductDTO, CancellationToken cancellationToken)
        {
            GeneralResponse generalResponse = new GeneralResponse();

            if (!ModelState.IsValid)
            {
                generalResponse.IsSuccess = false;
                generalResponse.Data = ModelState;
                return BadRequest(generalResponse);
            }
            
            var operationResult = await _productService.UpdateAsync(id, updateProductDTO, cancellationToken);
            generalResponse.IsSuccess = operationResult.IsSuccess;

            if(!operationResult.IsSuccess)
            {
                generalResponse.Data = operationResult.ErrorMessage ;

                if(operationResult.ErrorType == ErrorType.NotFound)
                {
                    // Product not found
                    return NotFound(generalResponse);
                }
                else if(operationResult.ErrorType == ErrorType.BadRequest)
                {
                    // Category not found
                    return BadRequest(generalResponse);
                }
                else
                {
                    // Unknown ErrorType (Unchecked ErrorType)
                    return StatusCode(StatusCodes.Status500InternalServerError, generalResponse);
                }
            }

            generalResponse.Data = $"Product with id {id} updated successfully.";
            return Ok(generalResponse);
        }

        // Delete: api/Products/5
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<GeneralResponse>> Delete(int id, CancellationToken cancellationToken)
        {
            GeneralResponse generalResponse = new GeneralResponse();
            if (!ModelState.IsValid)
            {
                generalResponse.IsSuccess = false;
                generalResponse.Data = ModelState;
                return BadRequest(generalResponse);
            }

            var operationResult = await _productService.DeleteAsync(id, cancellationToken);
            generalResponse.IsSuccess = operationResult.IsSuccess;

            if (!operationResult.IsSuccess)
            {
                generalResponse.Data = operationResult.ErrorMessage;
                
                if(operationResult.ErrorType == ErrorType.NotFound)
                {
                    // Product not found
                    return NotFound(generalResponse);
                }
                else
                {
                    // Unknown ErrorType (Unchecked ErrorType)
                    return StatusCode(StatusCodes.Status500InternalServerError, generalResponse);
                }
            }

            generalResponse.Data = $"Product with id {id} deleted successfully.";
            return Ok(generalResponse);
        }
    }
}
