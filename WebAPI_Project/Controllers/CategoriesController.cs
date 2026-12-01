using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebAPI_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [Authorize]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GeneralResponse>> GetDetailsById(int id, CancellationToken cancellationToken)
        {
            #region Test Claims
            // Retrieve the claims of the authenticated user from the HttpContext
            //var UserName = User.Identity?.Name; // Get the username of the authenticated user
            //var UserId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value; // Get the UserId claim value
            //var isAdmin = User.IsInRole("Admin"); // Check if the user has the "Admin" role
            #endregion
            GeneralResponse generalResponse = new GeneralResponse();

            if (!ModelState.IsValid)
            {
                generalResponse.IsSuccess = false;
                generalResponse.Data = ModelState;
                return BadRequest(generalResponse);
            }

            var operationResult = await _categoryService.GetCategoryWithProductsNamesAsync(id, cancellationToken);
            generalResponse.IsSuccess = operationResult.IsSuccess;

            if (!operationResult.IsSuccess)
            {
                generalResponse.Data = operationResult.ErrorMessage;

                if (operationResult.ErrorType == ErrorType.NotFound)
                {
                    // Category not found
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
    }
}
