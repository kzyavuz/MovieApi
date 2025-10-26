using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata;
using MovieApi.Application.Features.CQRSDesignPattern.Commands.CategoryCommands;
using MovieApi.Application.Features.CQRSDesignPattern.Handlers.CategoryHandlers;
using MovieApi.Application.Features.CQRSDesignPattern.Queries.CategoryQueries;
namespace MovieApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly GetCategoryByIdQueryHandler _getCategoryByIdQueryHandler;
        private readonly GetCategoryQueryHandler _getCategoryQueryHandler;
        private readonly CreateCategoryCommandHandler _createCategoryCommandHandler;
        private readonly UpdateCategoryCommandHandler _updateCategoryCommandHandler;
        private readonly RemoveCategoryCommandHandler _removeCategoryCommandHandler;

        public CategoriesController(
            GetCategoryByIdQueryHandler getCategoryByIdQueryHandler,
            GetCategoryQueryHandler getCategoryQueryHandler,
            CreateCategoryCommandHandler createCategoryCommandHandler,
            UpdateCategoryCommandHandler updateCategoryCommandHandler,
            RemoveCategoryCommandHandler removeCategoryCommandHandler)
        {
            _getCategoryByIdQueryHandler = getCategoryByIdQueryHandler;
            _getCategoryQueryHandler = getCategoryQueryHandler;
            _createCategoryCommandHandler = createCategoryCommandHandler;
            _updateCategoryCommandHandler = updateCategoryCommandHandler;
            _removeCategoryCommandHandler = removeCategoryCommandHandler;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _getCategoryQueryHandler.Handle();
            return Ok(new { success = true, message = "Kategoriler getirildi.", data = categories });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest(new { success = false, message = "Geçersiz kategori ID." });

            var category = await _getCategoryByIdQueryHandler.Handle(new GetCategoryByIdQuery(id));
            if (category == null)
                return NotFound(new { success = false, message = "Kategori bulunamadı." });

            return Ok(new { success = true, message = "Kategori bulundu.", data = category });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryCommand command)
        {
            if (command == null || string.IsNullOrWhiteSpace(command.CategoryName))
                return BadRequest(new { success = false, message = "Kategori bilgileri eksik." });

            try
            {
                await _createCategoryCommandHandler.Handle(command);
                return Ok(new { success = true, message = "Kategori başarıyla eklendi." });
            }
            catch (Exception ex)
            {
                var errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return StatusCode(500, new { success = false, message = "Kategori eklenirken bir hata oluştu.", error = errorMessage });
            }
        }


        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateCategoryCommand command)
        {
            if (command == null || command.Id <= 0)
                return BadRequest(new { success = false, message = "Geçersiz kategori bilgisi." });

            try
            {
                await _updateCategoryCommandHandler.Handle(command);
                return Ok(new { success = true, message = "Kategori başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Kategori güncellenirken hata oluştu.", error = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest(new { success = false, message = "Geçersiz kategori ID." });

            try
            {
                await _removeCategoryCommandHandler.Handle(new RemoveCategoryCommand(id));
                return Ok(new { success = true, message = "Kategori başarıyla silindi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Kategori silinirken hata oluştu.", error = ex.Message });
            }
        }
    }
}
