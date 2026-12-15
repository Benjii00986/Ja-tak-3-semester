using JaTak.BusinessLogic.Services.Interfaces;
using JaTak.WebApi.DTOs;
using Microsoft.AspNetCore.Mvc;

// Forfatter: Andreas Larsen, Benyamin Mannan, Magnus Mortensen, Said Hamidi.
// Dato: 08-12-2026

namespace JaTak.WebApi.Controllers
{
    /// <summary>
    /// Provides endpoints for retrieving offer categories.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        /// <summary>
        /// Initializes a new instance of the CategoriesController class.
        /// </summary>
        /// <param name="categoryService">Service used to retrieve categories.</param>
        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        /// <summary>
        /// Retrieves all categories, including categories without offers.
        /// </summary>
        /// <returns>HTTP 200 OK with a list of categories.</returns>
        [HttpGet]
        public async Task<ActionResult<List<CategoryDto>>> GetAllCategories()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();

            var categoryDtos = categories.Select(category => new CategoryDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName
            }).ToList();

            return Ok(categoryDtos);
        }
    }
}