using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IUserRepository _userRepository;

        public CategoryController(ICategoryService categoryService, IUserRepository userRepository)
        {
            _categoryService = categoryService;
            _userRepository = userRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetAllCategories()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> GetCategoryById(long id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> AddCategory([FromQuery] long vendorId, [FromBody] Category category)
        {
            var user = await _userRepository.GetByIdAsync(vendorId);
            if (user == null || !"VENDOR".Equals(user.Role, StringComparison.OrdinalIgnoreCase))
            {
                return StatusCode(403, "Only logged-in vendors can create categories.");
            }
            try
            {
                var saved = await _categoryService.AddCategoryAsync(category);
                return Ok(saved);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Category>> UpdateCategory(long id, [FromBody] Category category)
        {
            try
            {
                var updated = await _categoryService.UpdateCategoryAsync(id, category);
                return Ok(updated);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<string>> DeleteCategory(long id)
        {
            try
            {
                await _categoryService.DeleteCategoryAsync(id);
                return Ok("Category Deleted Successfully");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
