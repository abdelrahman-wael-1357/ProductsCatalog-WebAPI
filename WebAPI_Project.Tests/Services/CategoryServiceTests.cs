using FakeItEasy;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Text;
using WebAPI_Project.DTOs;
using WebAPI_Project.Enums;
using WebAPI_Project.Models;
using WebAPI_Project.Repositories;
using WebAPI_Project.ResultPatterns;
using WebAPI_Project.Services;


namespace WebAPI_Project.Tests.Services
{
    public class CategoryServiceTests
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly CategoryService _sut;
        public CategoryServiceTests()
        {
            _categoryRepository = A.Fake<ICategoryRepository>();
            _sut = new CategoryService(_categoryRepository);
        }

        [Fact]
        public async Task GetCategoryWithProductsNamesAsync_CategoryNotFound_ReturnsFailureNotFound()
        {
            //Arrange
            A.CallTo(() => _categoryRepository.GetCategoryWithProductsNamesAsync(
                A<int>.Ignored,
                A<CancellationToken>.Ignored))
                .Returns(Task.FromResult<Category?>(null));
            var categoryId = 1;

            //Act
            var result = await _sut.GetCategoryWithProductsNamesAsync(categoryId);

            //Assert
            result.Should().BeOfType<OperationResult<CategoryWithProductsNamesDTO>>();

            result.IsSuccess.Should().BeFalse();
            result.ErrorType.Should().Be(ErrorType.NotFound);
            result.ErrorMessage.Should().Be($"Category with id {categoryId} not found.");
            result.Data.Should().BeNull();
        }

        [Fact]
        public async Task GetCategoryWithProductsNamesAsync_CategoryFoundAndHasProducts_ReturnsSuccessWithListOfProductsNames()
        {
            //Arrange
            var category = new Category()
            {
                Id = 1,
                Name = "Category Test",
                Products = new List<Product>()
                {
                    new Product(){Id = 1, Name = "test product 1"},
                    new Product(){Id = 2, Name = "test product 2"}
                }
            };
            var expectedDTO = new CategoryWithProductsNamesDTO()
            {
                Id = category.Id,
                Name = category.Name,
                ProductsNames = category.Products.Select(c => c.Name).ToList()
            };
            A.CallTo(() => _categoryRepository.GetCategoryWithProductsNamesAsync(
                A<int>.Ignored,
                A<CancellationToken>.Ignored))
                .Returns(Task.FromResult<Category?>(category));
            var categoryId = 1;

            //Act
            var result = await _sut.GetCategoryWithProductsNamesAsync(categoryId);

            //Assert
            result.Should().BeOfType<OperationResult<CategoryWithProductsNamesDTO>>();

            result.IsSuccess.Should().BeTrue();
            result.ErrorType.Should().Be(ErrorType.None);
            result.Data.Should().NotBeNull();
            //result.Data.Should().BeEquivalentTo(
            //    category, 
            //    options => options.Excluding(c => c.Products));
            //result.Data.ProductsNames.Should().
            //    BeEquivalentTo(category.Products.Select(c => c.Name).ToList());
            result.Data.Should().BeEquivalentTo(expectedDTO);
        }

        [Fact]
        public async Task GetCategoryWithProductsNamesAsync_CategoryFoundButDoNotHaveProducts_ReturnsSuccessWithEmptyListOfProductsNames()
        {
            //Arrange
            var category = new Category()
            {
                Id = 1,
                Name = "Category Test"
                // No Products to test NullReferenceException 
                //Products = new List<Product>()
                //{
                //    new Product(){Id = 1, Name = "test product 1"},
                //    new Product(){Id = 2, Name = "test product 2"}
                //}
            };
            A.CallTo(() => _categoryRepository.GetCategoryWithProductsNamesAsync(
                A<int>.Ignored,
                A<CancellationToken>.Ignored))
                .Returns(Task.FromResult<Category?>(category));
            var categoryId = 1;

            //Act
            var result = await _sut.GetCategoryWithProductsNamesAsync(categoryId);

            //Assert
            result.Should().BeOfType<OperationResult<CategoryWithProductsNamesDTO>>();

            result.IsSuccess.Should().BeTrue();
            result.ErrorType.Should().Be(ErrorType.None);
            result.Data.Should().NotBeNull();
            //result.Data.Should().BeEquivalentTo(
            //    category,
            //    options => options.Excluding(c => c.Products));
            result.Data.Should().BeEquivalentTo(
                  category,
                  options => options.ExcludingMissingMembers());
            result.Data.ProductsNames.Should().BeEmpty();
        }

    }
}
