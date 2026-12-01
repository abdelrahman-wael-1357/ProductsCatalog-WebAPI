using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using WebAPI_Project.Data;
using WebAPI_Project.Models;
using WebAPI_Project.Repositories;

namespace WebAPI_Project.Tests.Repositories
{
    public class ProductRepositoryTests : IDisposable
    {
        private readonly ITIContext _context;
        private readonly ProductRepository _sut;
        public ProductRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ITIContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _context = new ITIContext(options);
            _sut = new ProductRepository(_context);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        [Fact]
        public async Task GetAllAsync_ThereAreNoProducts_ReturnsEmptyListOfProducts()
        {
            //Arrange

            //Act
            var result = await _sut.GetAllAsync();

            //Assert
            result.Should().BeOfType<List<Product>>();
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }

        [Fact]
        public async Task GetAllAsync_ThereAreProducts_ReturnsListOfProducts()
        {
            //Arrange
            var products = new List<Product>()
            {
                new Product()
                {
                    Name = "Test Product 1",
                    Price = 50,
                    Description = "Description test 1",
                    Quantity = 2,
                    CategoryId = 1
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
            _context.Products.AddRange(products);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            //Act
            var result = await _sut.GetAllAsync();

            //Assert
            result.Should().BeOfType<List<Product>>();
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(products);
        }

        [Fact]
        public async Task GetByIdAsync_ProductNotFound_ReturnsNull()
        {
            //Arrange
            var productId = 1;

            //Act
            var result = await _sut.GetByIdAsync(productId);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetByIdAsync_ProductFound_ReturnsProduct()
        {
            //Arrange
            var product = new Product()
            {
                Name = "Test Product 1",
                Price = 50,
                Description = "Description test 1",
                Quantity = 2,
                CategoryId = 1
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            //Act
            var result = await _sut.GetByIdAsync(product.Id);

            //Assert
            result.Should().BeOfType<Product>();
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(product);
        }

        [Fact]
        public async Task GetByNameAsync_ThereAreNoMatchProducts_ReturnsEmptyListOfProducts()
        {
            //Arrange
            var searchName = "mob";
            var products = new List<Product>()
            {
                new Product()
                {
                    Name = "Test Product 1",
                    Price = 50,
                    Description = "Description test 1",
                    Quantity = 2,
                    CategoryId = 1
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
            _context.Products.AddRange(products);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            //Act
            var result = await _sut.GetByNameAsync(searchName);

            //Assert
            result.Should().BeOfType<List<Product>>();
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }

        [Fact]
        public async Task GetByNameAsync_ThereAreProducts_ReturnsListOfProducts()
        {
            //Arrange
            var searchName = "1";
            var products = new List<Product>()
            {
                new Product()
                {
                    Name = "Test Product 1",
                    Price = 50,
                    Description = "Description test 1",
                    Quantity = 2,
                    CategoryId = 1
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
            _context.Products.AddRange(products);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            var expectedProducts = new List<Product>()
            {
                products[0]
            };

            //Act
            var result = await _sut.GetByNameAsync(searchName);

            //Assert
            result.Should().BeOfType<List<Product>>();
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedProducts);
        }

        [Fact]
        public async Task CreateAsync_ProductAdded_ReturnsProduct()
        {
            //Arrange
            var newProduct = new Product()
            {
                Name = "Test Product 1",
                Price = 50,
                Description = "Description test 1",
                Quantity = 2,
                CategoryId = 1
            };

            //Act
            var result = await _sut.CreateAsync(newProduct);
            _context.ChangeTracker.Clear();

            //Assert
            var productFromDb = await _context.Products.FirstOrDefaultAsync(p => p.Id == newProduct.Id);
            productFromDb.Should().NotBeNull();
            productFromDb.Should().BeOfType<Product>();
            productFromDb.Should().BeEquivalentTo(newProduct);
            result.Should().BeEquivalentTo(newProduct);
        }

        [Fact]
        public async Task UpdateAsync_ProductNotFound_ReturnsFalse()
        {
            //Arrange

            //Act
            var result = await _sut.UpdateAsync(1, new Product());

            //Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task UpdateAsync_ProductFoundAndUpdated_ReturnsTrue()
        {
            //Arrange
            var oldProduct = new Product()
            {
                Name = "Test Product 1",
                Price = 50,
                Description = "Description test 1",
                Quantity = 2,
                CategoryId = 1
            };
            _context.Products.Add(oldProduct);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            var updatedProduct = new Product()
            {
                Id = oldProduct.Id,
                Name = "Updated Test Product 1",
                Price = 23,
                Description = "Updated Description test 1",
                Quantity =9,
                CategoryId = null
            };

            //Act
            var result = await _sut.UpdateAsync(updatedProduct.Id, updatedProduct);
            _context.ChangeTracker.Clear();

            //Assert
            result.Should().BeTrue();
            var productFromDb = await _context.Products.FirstOrDefaultAsync(p => p.Id == oldProduct.Id);
            productFromDb.Should().BeEquivalentTo(updatedProduct);
        }

        [Fact]
        public async Task DeleteAsync_ProductNotFound_ReturnsFalse()
        {
            //Arrange
            var productId = 1;

            //Act
            var result = await _sut.DeleteAsync(productId);

            //Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task DeleteAsync_ProductFoundAndDeleted_ReturnsTrue()
        {
            //Arrange
            var product = new Product()
            {
                Name = "Test Product 1",
                Price = 50,
                Description = "Description test 1",
                Quantity = 2,
                CategoryId = 1
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            //Act
            var result = await _sut.DeleteAsync(product.Id);
            _context.ChangeTracker.Clear();

            //Assert
            result.Should().BeTrue();
            var isFound = await _context.Products.AnyAsync(p => (p.Id == product.Id));
            isFound.Should().BeFalse();
        }

    }
}
