using FakeItEasy;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI_Project.Controllers;
using WebAPI_Project.DTOs;
using WebAPI_Project.ResultPatterns;
using WebAPI_Project.Services;
using WebAPI_Project.Enums;
using WebAPI_Project.Tests.Validation;
using FluentAssertions;

namespace WebAPI_Project.Tests.Controllers
{
    public class ProductsControllerTests
    {
        private readonly IProductService _productService;
        private readonly ProductsController _sut;
        public ProductsControllerTests()
        {
            _productService = A.Fake<IProductService>();
            _sut = new ProductsController(_productService);
        }

        public static IEnumerable<object[]> GetData()
        {
            yield return new object[]
            {
                new List<ProductDTO>()
            };

            yield return new object[]
            {
                new List<ProductDTO>()
                {
                    new ProductDTO() 
                    {
                        Id = 1, 
                        Name = "Test Product 1",
                        Price = 50,
                        Description = "Description test 1",
                        Quantity = 2,
                        CategoryId = 1
                    },
                    new ProductDTO()
                    {
                        Id = 2,
                        Name = "Test Product 2",
                        Price = 50,
                        Description = "Description test 2",
                        Quantity = 3,
                        CategoryId = null
                    }
                }
            };
        }

        [Theory]
        [MemberData(nameof(GetData))]
        public async Task GetAll_WhenCalled_ReturnsSuccessWithListOfProductDTO(List<ProductDTO> data)
        {
            //Arrange
            
            A.CallTo(() => _productService.GetAllAsync(A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult<List<ProductDTO>>.Success(data)));

            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = true,
                Data = data
            };
            //Act
            var result = await _sut.GetAll(default);

            //Assert
            ControllerResultValidation.Validate<OkObjectResult>(result, StatusCodes.Status200OK, expectedGeneralResponse);
        }

        [Fact]
        public async Task GetById_InValidModelState_ReturnsFailureBadRequest()
        {
            //Arrange
            _sut.ModelState.AddModelError("id", "Invalid product id");
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = false,
                Data = _sut.ModelState
            };

            //Act
            var result = await _sut.GetById(1, default);

            //Assert
            ControllerResultValidation.Validate<BadRequestObjectResult>(result, StatusCodes.Status400BadRequest, expectedGeneralResponse);
            A.CallTo(() => _productService.GetByIdAsync(A<int>.Ignored, A<CancellationToken>.Ignored))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task GetById_OperationFailedProductNotFound_ReturnsFailureNotFound()
        {
            //Arrange
            var productId = 1;
            A.CallTo(() => _productService.GetByIdAsync(
                    A<int>.Ignored,     
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult<ProductDTO>
                    .Failure(ErrorType.NotFound, $"Product with ID '{productId}' not found")));
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = false,
                Data = $"Product with ID '{productId}' not found"
            };

            //Act
            var result = await _sut.GetById(productId, default);

            //Assert
            ControllerResultValidation.Validate<NotFoundObjectResult>(result, StatusCodes.Status404NotFound, expectedGeneralResponse);
        }

        [Fact]
        public async Task GetById_OperationFailedUnKnownErrorType_ReturnsFailureInternalServerError()
        {
            //Arrange
            var productId = 1;
            A.CallTo(() => _productService.GetByIdAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult<ProductDTO>
                    .Failure(ErrorType.UnKnown, "Unknown Error Type")));
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = false,
                Data = "Unknown Error Type"
            };

            //Act
            var result = await _sut.GetById(productId, default);

            //Assert
            ControllerResultValidation.Validate<ObjectResult>(result, StatusCodes.Status500InternalServerError, expectedGeneralResponse);
        }

        [Fact]
        public async Task GetById_OperationSuccessedProductFound_ReturnsSuccessWithProductDTO()
        {
            //Arrange
            var productId = 1;
            var product = new ProductDTO()
            {
                Id = 1,
                Name = "Test Product 1",
                Price = 50,
                Description = "Description test 1",
                Quantity = 2,
                CategoryId = 1
            };
            A.CallTo(() => _productService.GetByIdAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult<ProductDTO>
                    .Success(product)));
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = true,
                Data = product
            };

            //Act
            var result = await _sut.GetById(productId, default);

            //Assert
            ControllerResultValidation.Validate<OkObjectResult>(result, StatusCodes.Status200OK, expectedGeneralResponse);
        }

        [Fact]
        public async Task GetByName_InValidModelState_ReturnsFailureBadRequest()
        {
            //Arrange 
            _sut.ModelState.AddModelError("name", "Name is required");
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = false,
                Data = _sut.ModelState
            };

            //Act
            var result = await _sut.GetByName("", default);

            //Assert
            ControllerResultValidation.Validate<BadRequestObjectResult>(result, StatusCodes.Status400BadRequest, expectedGeneralResponse);
            A.CallTo(() => _productService.GetByNameAsync(A<string>.Ignored, A<CancellationToken>.Ignored))
                .MustNotHaveHappened();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetByName_OperationFailedInValidSearchName_ReturnsFailureBadRequest(string? name)
        {
            //Arrange 
            A.CallTo(() => _productService.GetByNameAsync(
                    A<string>.Ignored, 
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult<List<ProductDTO>>
                    .Failure(ErrorType.BadRequest, "Name cannot be null, empty, or whitespace.")));
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = false,
                Data = "Name cannot be null, empty, or whitespace."
            };

            //Act
            var result = await _sut.GetByName(name!, default);

            //Assert
            ControllerResultValidation.Validate<BadRequestObjectResult>(result, StatusCodes.Status400BadRequest, expectedGeneralResponse);
        }

        [Fact]
        public async Task GetByName_OperationFailedUnKnownErrorType_ReturnsFailureInternalServerError()
        {
            //Arrange 
            A.CallTo(() => _productService.GetByNameAsync(
                    A<string>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult<List<ProductDTO>>
                    .Failure(ErrorType.UnKnown, "UnKnown Error Type")));
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = false,
                Data = "UnKnown Error Type"
            };

            //Act
            var result = await _sut.GetByName("name", default);

            //Assert
            ControllerResultValidation.Validate<ObjectResult>(result, StatusCodes.Status500InternalServerError, expectedGeneralResponse);
        }

        [Theory]
        [MemberData(nameof(GetData))]
        public async Task GetByName_OperationSuccessedWhenCalled_ReturnsSuccessWithListOfProductDTO(List<ProductDTO> data)
        {
            //Arrange 
            A.CallTo(() => _productService.GetByNameAsync(
                    A<string>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult<List<ProductDTO>>
                    .Success(data)));
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = true,
                Data = data
            };

            //Act
            var result = await _sut.GetByName("name", default);

            //Assert
            ControllerResultValidation.Validate<OkObjectResult>(result, StatusCodes.Status200OK, expectedGeneralResponse);
        }

        [Fact]
        public async Task Create_InValidModelState_ReturnsFailureBadRequest()
        {
            //Arrange 
            _sut.ModelState.AddModelError("", "Invalid Inputs");
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = false,
                Data = _sut.ModelState
            };

            //Act
            var result = await _sut.Create(new CreateProductDTO(), default);

            //Assert
            ControllerResultValidation.Validate<BadRequestObjectResult>(result, StatusCodes.Status400BadRequest, expectedGeneralResponse);
            A.CallTo(() => _productService.CreateAsync(A<CreateProductDTO>.Ignored, A<CancellationToken>.Ignored))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task Create_OperationFailedCategoryNotFound_ReturnsFailureBadRequest()
        {
            //Arrange 
            var categoryId = 3;
            var newProduct = new CreateProductDTO()
            {
                Name = "Test Product 2",
                Price = 50,
                Description = "Description test 2",
                Quantity = 3,
                CategoryId = categoryId
            };
            A.CallTo(() => _productService.CreateAsync(
                    A<CreateProductDTO>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult<ProductDTO>
                    .Failure(ErrorType.BadRequest, $"Category with ID '{categoryId}' not found")));
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = false,
                Data = $"Category with ID '{categoryId}' not found"
            };

            //Act
            var result = await _sut.Create(newProduct, default);

            //Assert
            ControllerResultValidation.Validate<BadRequestObjectResult>(result, StatusCodes.Status400BadRequest, expectedGeneralResponse);
        }

        [Fact]
        public async Task Create_OperationFailedUnKnownErrorType_ReturnsFailureInternalServerError()
        {
            //Arrange 
            var categoryId = 3;
            var newProduct = new CreateProductDTO()
            {
                Name = "Test Product 2",
                Price = 50,
                Description = "Description test 2",
                Quantity = 3,
                CategoryId = categoryId
            };
            A.CallTo(() => _productService.CreateAsync(
                    A<CreateProductDTO>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult<ProductDTO>
                    .Failure(ErrorType.UnKnown, "UnKnown Error Type")));
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = false,
                Data = "UnKnown Error Type"
            };

            //Act
            var result = await _sut.Create(newProduct, default);

            //Assert
            ControllerResultValidation.Validate<ObjectResult>(result, StatusCodes.Status500InternalServerError, expectedGeneralResponse);
        }

        [Fact]
        public async Task Create_OperationSuccessedNewProductCreated_ReturnsSuccessWithNewCreatedProductAndItsLocation()
        {
            //Arrange 
            var categoryId = 3;
            var newProduct = new CreateProductDTO()
            {
                Name = "Test Product 2",
                Price = 50,
                Description = "Description test 2",
                Quantity = 3,
                CategoryId = categoryId
            };
            var createdProduct = new ProductDTO()
            {
                Id = 1,
                Name = newProduct.Name,
                Price = newProduct.Price,
                Description = newProduct.Description,
                Quantity = newProduct.Quantity ?? 0,
                CategoryId = newProduct.CategoryId
            };
            A.CallTo(() => _productService.CreateAsync(
                    A<CreateProductDTO>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult<ProductDTO>
                    .Success(createdProduct)));
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = true,
                Data = createdProduct
            };

            //Act
            var result = await _sut.Create(newProduct, default);

            //Assert
            var createdResult = ControllerResultValidation.Validate<CreatedAtActionResult>
                (result, StatusCodes.Status201Created, expectedGeneralResponse);

            createdResult.ActionName.Should().Be(nameof(ProductsController.GetById));
            createdResult.RouteValues!["id"].Should().Be(createdProduct.Id);
        }

        [Fact]
        public async Task Update_InValidModelState_ReturnsFailureBadRequest()
        {
            //Arrange
            _sut.ModelState.AddModelError("", "InValid Inputs");
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = false,
                Data = _sut.ModelState
            };

            //Act
            var result = await _sut.Update(1, new UpdateProductDTO(), default);

            //Assert
            ControllerResultValidation.Validate<BadRequestObjectResult>(result, StatusCodes.Status400BadRequest, expectedGeneralResponse);
            A.CallTo(() => _productService.UpdateAsync(A<int>.Ignored, A<UpdateProductDTO>.Ignored, A<CancellationToken>.Ignored))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task Update_OperationFailedProductNotFound_ReturnsFailureNotFound()
        {
            //Arrange
            var productId = 1;
            var updateProductDTO = new UpdateProductDTO()
            {
                Name = "Test Product 2",
                Price = 50,
                Description = "Description test 2",
                Quantity = 3,
                CategoryId = null
            };
            A.CallTo(() => _productService.UpdateAsync(A<int>.Ignored, A<UpdateProductDTO>.Ignored, A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult.Failure(ErrorType.NotFound, $"Product with ID '{productId}' not found")));
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = false,
                Data = $"Product with ID '{productId}' not found"
            };
            //Act
            var result = await _sut.Update(productId, updateProductDTO, default);

            //Assert
            ControllerResultValidation.Validate<NotFoundObjectResult>(result, StatusCodes.Status404NotFound, expectedGeneralResponse);
        }

        [Fact]
        public async Task Update_OperationFailedCategoryNotFound_ReturnsFailureBadRequest()
        {
            //Arrange
            var productId = 1;
            var updateProductDTO = new UpdateProductDTO()
            {
                Name = "Test Product 2",
                Price = 50,
                Description = "Description test 2",
                Quantity = 3,
                CategoryId = 9
            };
            A.CallTo(() => _productService.UpdateAsync(A<int>.Ignored, A<UpdateProductDTO>.Ignored, A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult.Failure(ErrorType.BadRequest, $"Category with ID '{updateProductDTO.CategoryId.Value}' not found")));
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = false,
                Data = $"Category with ID '{updateProductDTO.CategoryId.Value}' not found"
            };
            //Act
            var result = await _sut.Update(productId, updateProductDTO, default);

            //Assert
            ControllerResultValidation.Validate<BadRequestObjectResult>(result, StatusCodes.Status400BadRequest, expectedGeneralResponse);
        }

        [Fact]
        public async Task Update_OperationFailedUnKnownErrorType_ReturnsFailureInternalServerError()
        {
            //Arrange
            var productId = 1;
            var updateProductDTO = new UpdateProductDTO()
            {
                Name = "Test Product 2",
                Price = 50,
                Description = "Description test 2",
                Quantity = 3,
                CategoryId = 9
            };
            A.CallTo(() => _productService.UpdateAsync(A<int>.Ignored, A<UpdateProductDTO>.Ignored, A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult.Failure(ErrorType.UnKnown, "UnKnown Error Type")));
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = false,
                Data = "UnKnown Error Type"
            };
            //Act
            var result = await _sut.Update(productId, updateProductDTO, default);

            //Assert
            ControllerResultValidation.Validate<ObjectResult>(result, StatusCodes.Status500InternalServerError, expectedGeneralResponse);
        }

        [Fact]
        public async Task Update_OperationSuccessedProductUpdated_ReturnsSuccessWithConfirmationMessage()
        {
            //Arrange
            var productId = 1;
            var updateProductDTO = new UpdateProductDTO()
            {
                Name = "Test Product 2",
                Price = 50,
                Description = "Description test 2",
                Quantity = 3,
                CategoryId = 9
            };
            A.CallTo(() => _productService.UpdateAsync(A<int>.Ignored, A<UpdateProductDTO>.Ignored, A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult.Success()));
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = true,
                Data = $"Product with id {productId} updated successfully."
            };
            //Act
            var result = await _sut.Update(productId, updateProductDTO, default);

            //Assert
            ControllerResultValidation.Validate<OkObjectResult>(result, StatusCodes.Status200OK, expectedGeneralResponse);
        }

        [Fact]
        public async Task Delete_InValidModelState_ReturnsFailureBadRequest()
        {
            //Arrange
            _sut.ModelState.AddModelError("id", "Invalid id value");
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = false,
                Data = _sut.ModelState
            };

            //Act
            var result = await _sut.Delete(1,default);

            //Assert
            ControllerResultValidation.Validate<BadRequestObjectResult>(result, StatusCodes.Status400BadRequest, expectedGeneralResponse);
            A.CallTo(() => _productService.DeleteAsync(A<int>.Ignored, A<CancellationToken>.Ignored))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task Delete_OperationFailedProductNotFound_ReturnsFailureNotFound()
        {
            //Arrange
            var productId = 5;
            A.CallTo(() => _productService.DeleteAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult
                    .Failure(ErrorType.NotFound, $"Product with ID '{productId}' not found")));
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = false,
                Data = $"Product with ID '{productId}' not found"
            };

            //Act
            var result = await _sut.Delete(productId, default);

            //Assert
            ControllerResultValidation.Validate<NotFoundObjectResult>(result, StatusCodes.Status404NotFound, expectedGeneralResponse);
        }

        [Fact]
        public async Task Delete_OperationFailedUnKnownErrorType_ReturnsFailureInternalServerError()
        {
            //Arrange
            var productId = 5;
            A.CallTo(() => _productService.DeleteAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult
                    .Failure(ErrorType.UnKnown, "UnKnown Error Type")));
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = false,
                Data = "UnKnown Error Type"
            };

            //Act
            var result = await _sut.Delete(productId, default);

            //Assert
            ControllerResultValidation.Validate<ObjectResult>(result, StatusCodes.Status500InternalServerError, expectedGeneralResponse);
        }

        [Fact]
        public async Task Delete_OperationSuccessedProductDeleted_ReturnsSuccessWithConfirmationMessage()
        {
            //Arrange
            var productId = 5;
            A.CallTo(() => _productService.DeleteAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult
                    .Success()));
            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = true,
                Data = $"Product with id {productId} deleted successfully."
            };

            //Act
            var result = await _sut.Delete(productId, default);

            //Assert
            ControllerResultValidation.Validate<OkObjectResult>(result, StatusCodes.Status200OK, expectedGeneralResponse);
        }
    }
}