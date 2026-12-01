using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using WebAPI_Project.ResultPatterns;

namespace WebAPI_Project.Tests.Validation
{
    public class ControllerResultValidation
    {
        public static TResult Validate<TResult>(ActionResult<GeneralResponse> result, 
                                             int expectedStatusCode, 
                                             GeneralResponse expectedGeneralResponse) where TResult : ObjectResult
        {
            result.Should().BeOfType<ActionResult<GeneralResponse>>();
            
            result.Result.Should().BeOfType<TResult>();
            var objectResult = result.Result.As<TResult>();

            objectResult.Should().NotBeNull();
            objectResult.StatusCode.Should().Be(expectedStatusCode);
            objectResult.Value.Should().BeEquivalentTo(expectedGeneralResponse);

            // We will return objectResult عشان لو فى أى Test Case محتاجة تعمل فحوصات اضافية عليه
            return objectResult;
        }
        /*
        public static void Validate(object result, Type resultType, GeneralResponse expectedGeneralResponse) 
        {
            result.Should().BeOfType<ActionResult<GeneralResponse>>();
            
            if(resultType.ToString() == typeof(OkObjectResult).ToString())
            {
                ValidateOk((ActionResult<GeneralResponse>)result, expectedGeneralResponse);
            }
            else if (resultType.ToString() == typeof(CreatedAtActionResult).ToString())
            {
                ValidateCreated((ActionResult<GeneralResponse>)result, expectedGeneralResponse);
            }
            else if(resultType.ToString() == typeof(NotFoundObjectResult).ToString())
            {
                ValidateNotFound((ActionResult<GeneralResponse>)result, expectedGeneralResponse);
            }
            else if (resultType.ToString() == typeof(BadRequestObjectResult).ToString())
            {
                ValidateBadRequest((ActionResult<GeneralResponse>)result, expectedGeneralResponse);
            }
            else if (resultType.ToString() == typeof(ObjectResult).ToString())
            {
                ValidateInternalServerError((ActionResult<GeneralResponse>)result, expectedGeneralResponse);
            }
            else
            {
                throw new Exception();
            }
        }

        private static void ValidateOk(ActionResult<GeneralResponse> result, GeneralResponse expectedGeneralResponse)
        {
            result.Result.Should().BeOfType<OkObjectResult>();
            var okObjectResult = result.Result.As<OkObjectResult>();
            
            okObjectResult.Should().NotBeNull();
            okObjectResult.StatusCode.Should().Be(StatusCodes.Status200OK);
            okObjectResult.Value.Should().BeEquivalentTo(expectedGeneralResponse);
        }
        private static void ValidateCreated(ActionResult<GeneralResponse> result, GeneralResponse expectedGeneralResponse)
        {
            result.Result.Should().BeOfType<CreatedAtActionResult>();
            var createdAtActionResult = result.Result.As<CreatedAtActionResult>();

            createdAtActionResult.Should().NotBeNull();
            createdAtActionResult.StatusCode.Should().Be(StatusCodes.Status201Created);
            createdAtActionResult.Value.Should().BeEquivalentTo(expectedGeneralResponse);
        }
        private static void ValidateBadRequest(ActionResult<GeneralResponse> result, GeneralResponse expectedGeneralResponse)
        {
            result.Result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestObjectResult = result.Result.As<BadRequestObjectResult>();

            badRequestObjectResult.Should().NotBeNull();
            badRequestObjectResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            badRequestObjectResult.Value.Should().BeEquivalentTo(expectedGeneralResponse);
        }
        private static void ValidateNotFound(ActionResult<GeneralResponse> result, GeneralResponse expectedGeneralResponse)
        {
            result.Result.Should().BeOfType<NotFoundObjectResult>();
            var notFoundObjectResult = result.Result.As<NotFoundObjectResult>();

            notFoundObjectResult.Should().NotBeNull();
            notFoundObjectResult.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            notFoundObjectResult.Value.Should().BeEquivalentTo(expectedGeneralResponse);
        }
        private static void ValidateInternalServerError(ActionResult<GeneralResponse> result, GeneralResponse expectedGeneralResponse)
        {
            result.Result.Should().BeOfType<ObjectResult>();
            var objectResult = result.Result.As<ObjectResult>();

            objectResult.Should().NotBeNull();
            objectResult.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
            objectResult.Value.Should().BeEquivalentTo(expectedGeneralResponse);
        }
        */
    }
}
