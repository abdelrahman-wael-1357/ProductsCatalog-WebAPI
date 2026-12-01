using FakeItEasy;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using WebAPI_Project.Controllers;
using WebAPI_Project.DTOs;
using WebAPI_Project.Enums;
using WebAPI_Project.ResultPatterns;
using WebAPI_Project.Services;
using WebAPI_Project.Tests.Validation;

namespace WebAPI_Project.Tests.Controllers
{
    public class CategoriesControllerTests
    {
        private readonly ICategoryService _categoryService;
        private readonly CategoriesController _sut;
        public CategoriesControllerTests()
        {
            _categoryService = A.Fake<ICategoryService>();
            _sut = new CategoriesController(_categoryService);
        }

        [Fact]
        public async Task GetDetailsById_InValidModelState_ReturnsFailureBadRequest()
        {
            //Arrange
            var categoryId = "string id";
            
            _sut.ModelState.AddModelError("id", $"The value {categoryId} is not valid for id.");

            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = false,
                Data = _sut.ModelState
            };

            //Act
            var result = await _sut.GetDetailsById(1, default);

            //Assert
            ControllerResultValidation.Validate<BadRequestObjectResult>(result, StatusCodes.Status400BadRequest, expectedGeneralResponse);
            A.CallTo(() => _categoryService.GetCategoryWithProductsNamesAsync( A<int>.Ignored, A<CancellationToken>.Ignored))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task GetDetailsById_OperationFailedCategoryNotFound_ReturnsFailureNotFound()
        {
            //Arrange
            var categoryId = 1;
            A.CallTo(() => _categoryService.GetCategoryWithProductsNamesAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult<CategoryWithProductsNamesDTO>
                    .Failure(ErrorType.NotFound, $"Category with id {categoryId} not found.")));

            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = false,
                Data = $"Category with id {categoryId} not found."
            };

            //Act
            var result = await _sut.GetDetailsById(categoryId, default);

            //Assert
            ControllerResultValidation.Validate<NotFoundObjectResult>(result, StatusCodes.Status404NotFound, expectedGeneralResponse);
        }

        [Fact]
        public async Task GetDetailsById_OperationFailedUnKnownErrorType_ReturnsFailureInternalServerError()
        {
            //Arrange
            var categoryId = 1;
            A.CallTo(() => _categoryService.GetCategoryWithProductsNamesAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult<CategoryWithProductsNamesDTO>
                    .Failure(ErrorType.UnKnown, "UnKnown Error Occured")));

            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = false,
                Data = "UnKnown Error Occured"
            };

            //Act
            var result = await _sut.GetDetailsById(categoryId, default);

            //Assert
            ControllerResultValidation.Validate<ObjectResult>(result, StatusCodes.Status500InternalServerError, expectedGeneralResponse);
        }

        [Fact]
        public async Task GetDetailsById_OperationSuccessedCategoryFound_ReturnsSuccessWithCategoryDetails()
        {
            //Arrange
            var categoryId = 1;
            var categoryDetails = new CategoryWithProductsNamesDTO()
            {
                Id = categoryId,
                Name = "Category Test",
                ProductsNames = new List<string>()
                {
                    "Product 1 test",
                    "Product 2 test"
                }
            };
            A.CallTo(() => _categoryService.GetCategoryWithProductsNamesAsync(
                    A<int>.Ignored,
                    A<CancellationToken>.Ignored))
                .Returns(Task.FromResult(OperationResult<CategoryWithProductsNamesDTO>
                    .Success(categoryDetails)));

            var expectedGeneralResponse = new GeneralResponse()
            {
                IsSuccess = true,
                Data = categoryDetails
            };

            //Act
            var result = await _sut.GetDetailsById(categoryId, default);

            //Assert
            ControllerResultValidation.Validate<OkObjectResult>(result, StatusCodes.Status200OK, expectedGeneralResponse);
        }

    }
}
