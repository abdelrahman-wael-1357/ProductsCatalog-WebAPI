using System;
using System.Collections.Generic;
using System.Text;
using FakeItEasy;
using FluentAssertions;
using WebAPI_Project.Models;
using WebAPI_Project.Services;
using WebAPI_Project.Repositories;
using WebAPI_Project.Enums;
using WebAPI_Project.DTOs;
using WebAPI_Project.ResultPatterns;

namespace WebAPI_Project.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ProductService _sut;
        public ProductServiceTests()
        {
            _productRepository = A.Fake<IProductRepository>();
            _categoryRepository = A.Fake<ICategoryRepository>();
            _sut = new ProductService(_productRepository, _categoryRepository);
        }

        // 1. هنعمل دالة Static بترجع IEnumerable<object[]> عشان تغذي التيست بالداتا
        public static IEnumerable<object[]> GetProductTestData()
        {
            // الحالة الأولى: لستة فاضية
            yield return new object[] { new List<Product>() };

            // الحالة الثانية: لستة فيها منتجات
            yield return new object[]
            {
                new List<Product>
                {
                    new Product { Id = 1, Name = "Test Product 1", Price = 10.0m, Description = "Test Description 1", Quantity = 5, CategoryId = 1 },
                    new Product { Id = 2, Name = "Test Product 2", Price = 20.0m, Description = "Test Description 2", Quantity = 10, CategoryId = 2 }
                }
            };
        }

        // 2. هنستخدم MemberData بدل InlineData
        [Theory]
        [MemberData(nameof(GetProductTestData))] // بنشاور على اسم الدالة اللي فوق
        public async Task GetAllAsync_WhenCalled_ReturnsSuccessWithListOfProductDTO(List<Product> products)
        {
            //Arrange
            A.CallTo(() => _productRepository.GetAllAsync(A<CancellationToken>.Ignored))
                .Returns(Task.FromResult<List<Product>>(products));

            //Act
            var result = await _sut.GetAllAsync();

            //Assert
            result.Should().BeOfType<OperationResult<List<ProductDTO>>>();
            
            result.IsSuccess.Should().BeTrue();
            result.ErrorType.Should().Be(ErrorType.None);
            result.Data.Should().NotBeNull();
            result.Data.Should().BeEquivalentTo(
                products,
                options => options.Excluding(p => new { p.Id, p.Category })
                .WithStrictOrdering());
            //for(int i = 0; i < products.Count; i++)
            //{
            //    result.Data[i].Should().BeEquivalentTo(
            //        products[i], 
            //        options => options.Excluding(p => new { p.Id , p.Category }));
            //}
        }

        [Fact]
        public async Task GetByIdAsync_ProductFound_ReturnsSuccessWithProductDTO()
        {
            //Arrange

            var product = new Product
            {
                Id = 1,
                Name = "Test Product",
                Price = 10.0m,
                Description = "Test Description",
                Quantity = 5,
                CategoryId = 1
            };

            A.CallTo(() => _productRepository.GetByIdAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult<Product?>(product));

            //Act
            var result = await _sut.GetByIdAsync(1);
            
            //Assert
            result.Should().BeOfType<OperationResult<ProductDTO>>();

            result.IsSuccess.Should().BeTrue();
            result.ErrorType.Should().Be(ErrorType.None);

            result.Data.Should().NotBeNull();
            result.Data.Should().BeEquivalentTo(
                product, 
                options => options.Excluding(p => p.Category));
            //result.Data.Id.Should().Be(product.Id);
            //result.Data.Name.Should().Be(product.Name);
            //result.Data.Price.Should().Be(product.Price);
            //result.Data.Description.Should().Be(product.Description);
            //result.Data.Quantity.Should().Be(product.Quantity);
            //result.Data.CategoryId.Should().Be(product.CategoryId);
        }

        [Fact]
        public async Task GetByIdAsync_ProductNotFound_ReturnsFailureNotFound()
        {
            //Arrange
            var productId = 5;

            A.CallTo(() => _productRepository.GetByIdAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult<Product?>(null));

            //Act
            var result = await _sut.GetByIdAsync(5);

            //Assert
            result.Should().BeOfType<OperationResult<ProductDTO>>();

            result.IsSuccess.Should().BeFalse();
            result.ErrorType.Should().Be(ErrorType.NotFound);
            result.Data.Should().BeNull();
            result.ErrorMessage.Should().Be($"Product with ID '{productId}' not found");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetByNameAsync_NameIsNullOrWhiteSpace_ReturnsFailureBadRequest(string? name)
        {
            //Arrange

            //Act
            var result = await _sut.GetByNameAsync(name!);

            //Assert
            result.Should().BeOfType<OperationResult<List<ProductDTO>>>();

            result.IsSuccess.Should().BeFalse();
            result.ErrorType.Should().Be(ErrorType.BadRequest);
            result.Data.Should().BeNull();
            result.ErrorMessage.Should().Be("Name cannot be null, empty, or whitespace.");
        }

        [Fact]
        public async Task GetByNameAsync_NameIsNotNullOrWhiteSpace_ReturnsSuccessWithListOfProductDTO()
        {
            //Arrange
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Test Product 1", Price = 10.0m, Description = "Test Description 1", Quantity = 5, CategoryId = 1 },
                new Product { Id = 2, Name = "Test Product 2", Price = 20.0m, Description = "Test Description 2", Quantity = 10, CategoryId = 2 }
            };
            A.CallTo(() => _productRepository.GetByNameAsync(
                    A<string>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(products));

            //Act
            var result = await _sut.GetByNameAsync("Test");
            
            //Assert
            result.Should().BeOfType<OperationResult<List<ProductDTO>>>();
            result.IsSuccess.Should().BeTrue();
            result.ErrorType.Should().Be(ErrorType.None);
            result.Data.Should().NotBeNull();
            result.Data.Count.Should().Be(products.Count);
            result.Data.Should().BeEquivalentTo(
                products,
                options => options.Excluding(p => p.Category)
                .WithStrictOrdering());
            //for (int i = 0; i < products.Count; i++)
            //{
            //    result.Data[i].Should().BeEquivalentTo(
            //        products[i],
            //        options => options.Excluding(p => p.Category));
            //    //result.Data[i].Id.Should().Be(products[i].Id);
            //    //result.Data[i].Name.Should().Be(products[i].Name);
            //    //result.Data[i].Price.Should().Be(products[i].Price);
            //    //result.Data[i].Description.Should().Be(products[i].Description);
            //    //result.Data[i].Quantity.Should().Be(products[i].Quantity);
            //    //result.Data[i].CategoryId.Should().Be(products[i].CategoryId);
            //}
        }

        [Fact]
        public async Task DeleteAsync_ProductNotFound_ReturnsFailureNotFound()
        {
            //Arrange
            var productId = 5;
            A.CallTo(() => _productRepository.DeleteAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(false));

            //Act
            var result = await _sut.DeleteAsync(productId);
            
            //Assert
            result.Should().BeOfType<OperationResult>();
            result.IsSuccess.Should().BeFalse();
            result.ErrorType.Should().Be(ErrorType.NotFound);
            result.ErrorMessage.Should().Be($"Product with ID '{productId}' not found");

            A.CallTo(() => _productRepository.DeleteAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task DeleteAsync_ProductFound_ReturnsSuccess()
        {
            //Arrange
            var productId = 5;
            A.CallTo(() => _productRepository.DeleteAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(true));
            //Act
            var result = await _sut.DeleteAsync(productId);

            //Assert
            result.Should().BeOfType<OperationResult>();
            result.IsSuccess.Should().BeTrue();
            result.ErrorType.Should().Be(ErrorType.None);

            A.CallTo(() => _productRepository.DeleteAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task CreateAsync_CategoryDoesNotExist_ReturnsFailureBadRequest()
        {
            //Arrange
            var createProductDTO = new CreateProductDTO
            {
                Name = "Test Product",
                Price = 10.0m,
                Description = "Test Description",
                Quantity = 5,
                CategoryId = 1
            };
            A.CallTo(() => _categoryRepository.ExistsAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(false));
            //Act
            var result = await _sut.CreateAsync(createProductDTO);
            //Assert
            result.Should().BeOfType<OperationResult<ProductDTO>>();
            result.IsSuccess.Should().BeFalse();
            result.ErrorType.Should().Be(ErrorType.BadRequest);
            result.Data.Should().BeNull();
            result.ErrorMessage.Should().Be($"Category with ID '{createProductDTO.CategoryId.Value}' not found");

            A.CallTo(() => _categoryRepository.ExistsAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .MustHaveHappenedOnceExactly();
           
            A.CallTo(() => _productRepository.CreateAsync(
                A<Product>.Ignored,
                A<CancellationToken>.Ignored))
                .MustNotHaveHappened();
        }

        [Theory]
        [InlineData(null, null, 0)]
        [InlineData(5, 10, 10)]
        public async Task CreateAsync_CategoryExistsOrNull_ReturnsSuccessWithProductDTO(int? categoryId, int? quantity, int expectedQuantitty)
        {
            //Arrange
            var createProductDTO = new CreateProductDTO
            {
                Name = "Test Product",
                Price = 10.0m,
                Description = "Test Description",
                Quantity = quantity,
                CategoryId = categoryId
            };
            A.CallTo(() => _categoryRepository.ExistsAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(true));

            //Act
            var result = await _sut.CreateAsync(createProductDTO);
            
            //Assert
            result.Should().BeOfType<OperationResult<ProductDTO>>();
            result.IsSuccess.Should().BeTrue();
            result.ErrorType.Should().Be(ErrorType.None);
            result.Data.Should().NotBeNull();
            result.Data.Should().BeEquivalentTo(
                createProductDTO,
                options => options.Excluding(p => p.Quantity));
            result.Data.Quantity.Should().Be(expectedQuantitty);
            //result.Data.Name.Should().Be(createProductDTO.Name);
            //result.Data.Price.Should().Be(createProductDTO.Price);
            //result.Data.Description.Should().Be(createProductDTO.Description);
            //result.Data.Quantity.Should().Be(createProductDTO.Quantity ?? 0);
            //result.Data.CategoryId.Should().Be(createProductDTO.CategoryId);

            A.CallTo(() => _productRepository.CreateAsync(
                A<Product>.Ignored,
                A<CancellationToken>.Ignored))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task UpdateAsync_CategoryDoesNotExist_ReturnsFailureBadRequest()
        {
            //Arrange
            var productId = 5;
            var updateProductDTO = new UpdateProductDTO
            {
                Name = "Test Product",
                Price = 10.0m,
                Description = "Test Description",
                Quantity = 5,
                CategoryId = 1
            };
            A.CallTo(() => _categoryRepository.ExistsAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(false));
            
            //Act
            var result = await _sut.UpdateAsync(productId, updateProductDTO);
            
            //Assert
            result.Should().BeOfType<OperationResult>();
            result.IsSuccess.Should().BeFalse();
            result.ErrorType.Should().Be(ErrorType.BadRequest);
            result.ErrorMessage.Should().Be($"Category with ID '{updateProductDTO.CategoryId.Value}' not found");

            A.CallTo(() => _categoryRepository.ExistsAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _productRepository.UpdateAsync(
                A<int>.Ignored,
                A<Product>.Ignored,
                A<CancellationToken>.Ignored))
                .MustNotHaveHappened();
        }

        [Theory]
        [InlineData(null)]
        [InlineData(5)]
        public async Task UpdateAsync_CategoryExistsOrNullAndProductFoundAndUpdateSuccessful_ReturnsSuccess(int? categoryId)
        {
            //Arrange
            var productId = 5;
            var updateProductDTO = new UpdateProductDTO
            {
                Name = "Test Product",
                Price = 10.0m,
                Description = "Test Description",
                Quantity = 5,
                CategoryId = categoryId
            };

            A.CallTo(() => _categoryRepository.ExistsAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(true));

            A.CallTo(() => _productRepository.UpdateAsync(
                    A<int>.Ignored,
                    A<Product>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(true));

            //Act
            var result = await _sut.UpdateAsync(productId, updateProductDTO);

            //Assert
            result.Should().BeOfType<OperationResult>();
            result.IsSuccess.Should().BeTrue();
            result.ErrorType.Should().Be(ErrorType.None);

            A.CallTo(() => _productRepository.UpdateAsync(
                    A<int>.Ignored,
                    A<Product>.Ignored,
                    A<CancellationToken>.Ignored))
                .MustHaveHappenedOnceExactly();
        }

        [Theory]
        [InlineData(null)]
        [InlineData(5)]
        public async Task UpdateAsync_CategoryExistsOrNullAndProductNotFound_ReturnsFailureNotFound(int? categoryId)
        {
            //Arrange
            var productId = 5;
            var updateProductDTO = new UpdateProductDTO
            {
                Name = "Test Product",
                Price = 10.0m,
                Description = "Test Description",
                Quantity = 5,
                CategoryId = categoryId
            };
            A.CallTo(() => _categoryRepository.ExistsAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(true));
            A.CallTo(() => _productRepository.UpdateAsync(
                    A<int>.Ignored,
                    A<Product>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(false));
            
            //Act
            var result = await _sut.UpdateAsync(productId, updateProductDTO);
            
            //Assert
            result.Should().BeOfType<OperationResult>();
            result.IsSuccess.Should().BeFalse();
            result.ErrorType.Should().Be(ErrorType.NotFound);
            result.ErrorMessage.Should().Be($"Product with ID '{productId}' not found");

            A.CallTo(() => _productRepository.UpdateAsync(
                    A<int>.Ignored,
                    A<Product>.Ignored,
                    A<CancellationToken>.Ignored))
                .MustHaveHappenedOnceExactly();
        }

    }
}
