using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using WebAPI_Project.Data;
using WebAPI_Project.DTOs;
using WebAPI_Project.Models;
using WebAPI_Project.Repositories;

namespace WebAPI_Project.Tests.Repositories
{
    public class CategoryRepositoryTests : IDisposable
    {
        private readonly ITIContext _context;
        private readonly CategoryRepository _sut;
        public CategoryRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ITIContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _context = new ITIContext(options);
            _sut = new CategoryRepository(_context);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        [Fact]
        public async Task GetCategoryWithProductsNamesAsync_CategoryNotFound_ReturnsNull()
        {
            //Arrange

            //Act
            var result = await _sut.GetCategoryWithProductsNamesAsync(1);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetCategoryWithProductsNamesAsync_CategoryFoundButHasNoProducts_ReturnsCategoryWithEmptyListOfProducts()
        {
            //Arrange
            var category = new Category()
            {
                Name = "Test Category"
            };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            //Act
            var result = await _sut.GetCategoryWithProductsNamesAsync(category.Id);

            //Assert
            result.Should().BeOfType<Category>();
            result.Should().NotBeNull();
            result.Id.Should().Be(category.Id);
            result.Name.Should().Be(category.Name);
            result.Products.Should().BeEmpty();
        }

        [Fact]
        public async Task GetCategoryWithProductsNamesAsync_CategoryFoundAndHasProducts_ReturnsCategoryWithProjectedProducts()
        {
            //Arrange
            var category = new Category()
            {
                Name = "Test Category"
            };
            List<Product> products = new List<Product>()
            {
                new Product()
                {
                    Name = "Test Product 1",
                    Price = 50,
                    Description = "Description test 1",
                    Quantity = 2,
                    Category = category
                },
                new Product()
                {
                    Name = "Test Product 2",
                    Price = 50,
                    Description = "Description test 2",
                    Quantity = 3,
                    CategoryId = null
                }
            };
            _context.Categories.Add(category);
            _context.Products.AddRange(products);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            List<Product> expectedProducts = new List<Product>()
            {
                new Product()
                {
                    Id = products[0].Id,
                    Name = "Test Product 1"
                }
            };

            //Act
            var result = await _sut.GetCategoryWithProductsNamesAsync(category.Id);

            //Assert
            result.Should().BeOfType<Category>();
            result.Should().NotBeNull();
            result.Id.Should().Be(category.Id);
            result.Name.Should().Be(category.Name);
            result.Products.Should().BeEquivalentTo(expectedProducts);
        }

        [Fact]
        public async Task ExistsAsync_CategoryDoesNotExist_ReturnsFalse()
        {
            //Arrange
            var categoryId = 1;

            //Act
            var result = await _sut.ExistsAsync(categoryId);

            //Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task ExistsAsync_CategoryExists_ReturnsTrue()
        {
            //Arrange
            var category = new Category()
            {
                Name = "Test Category"
            };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            //Act
            var result = await _sut.ExistsAsync(category.Id);

            //Assert
            result.Should().BeTrue();
        }
    }
}
