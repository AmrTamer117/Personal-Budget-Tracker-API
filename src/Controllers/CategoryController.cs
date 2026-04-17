using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Personal_Budget_Tracker_Api.DTO;
using Personal_Budget_Tracker_Api.Services;
using System.Security.Claims;

namespace Personal_Budget_Tracker_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService categoryService;

        private Guid UserId
        {
            get
            {
                var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return Guid.TryParse(idClaim, out var guid) ? guid : Guid.Empty;
            }
        }

        public CategoryController(ICategoryService categoryService)
        {
            this.categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            if (UserId == Guid.Empty) return Unauthorized();

            var categories = await categoryService.GetAllAsync(UserId);
            if (categories == null || !categories.Any())
            {
                return NotFound("No categories found.");
            }

            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            if (UserId == Guid.Empty) return Unauthorized();
            var category = await categoryService.GetByIdAsync(id, UserId);
            if (category == null)
            {
                return NotFound("Category not found in database.");
            }

            return Ok(category);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, CategoryRequestDTO request)
        {

            if (UserId == Guid.Empty) return Unauthorized();

            bool isEdited = await categoryService.Edit(id, request,UserId);
            if (isEdited)
            {
                return Ok();
            }

            return BadRequest("Invalid Category.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (UserId == Guid.Empty) return Unauthorized();
            bool isDeleted = await categoryService.DeleteByIdAsync(id,UserId);
            if (isDeleted)
            {
                return Ok();
            }

            return BadRequest();
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(CategoryRequestDTO request)
        {
            if (UserId == Guid.Empty) return Unauthorized();
            bool isAdded = await categoryService.Add(request,UserId);
            if (isAdded)
            {
                return Ok();
            }

            return BadRequest();
        }
    }
}