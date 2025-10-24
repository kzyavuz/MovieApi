using Microsoft.AspNetCore.Mvc;
using MovieApi.Application.Features.CQRSDesignPattern.Commands.MovieCommands;
using MovieApi.Application.Features.CQRSDesignPattern.Handlers.MovieHandlers;
using MovieApi.Application.Features.CQRSDesignPattern.Queries.MovieQueries;
namespace MovieApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly GetMovieByIdQueryHandler _getMovieByIdQueryHandler;
        private readonly GetMovieQueryHandler _getMovieQueryHandler;
        private readonly CreateMovieCommandHandler _createMovieCommandHandler;
        private readonly UpdateMovieCommandHandler _updateMovieCommandHandler;
        private readonly RemoveMovieCommandHandler _removeMovieCommandHandler;

        public MoviesController(
            GetMovieByIdQueryHandler getMovieByIdQueryHandler,
            GetMovieQueryHandler getMovieQueryHandler,
            CreateMovieCommandHandler createMovieCommandHandler,
            UpdateMovieCommandHandler updateMovieCommandHandler,
            RemoveMovieCommandHandler removeMovieCommandHandler)
        {
            _getMovieByIdQueryHandler = getMovieByIdQueryHandler;
            _getMovieQueryHandler = getMovieQueryHandler;
            _createMovieCommandHandler = createMovieCommandHandler;
            _updateMovieCommandHandler = updateMovieCommandHandler;
            _removeMovieCommandHandler = removeMovieCommandHandler;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _getMovieQueryHandler.Handle();
            return Ok(new { success = true, message = "Filmler getirildi.", data = data });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest(new { success = false, message = "Geçersiz Film ID." });

            var Movie = await _getMovieByIdQueryHandler.Handle(new GetMovieByIdQuery(id));
            if (Movie == null)
                return NotFound(new { success = false, message = "Film bulunamadı." });

            return Ok(new { success = true, message = "Film bulundu.", data = Movie });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMovieCommand command)
        {
            if (command == null || string.IsNullOrWhiteSpace(command.Title))
                return BadRequest(new { success = false, message = "Film bilgileri eksik." });

            try
            {
                await _createMovieCommandHandler.Handle(command);
                return Ok(new { success = true, message = "Film başarıyla eklendi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Film eklenirken bir hata oluştu.", error = ex.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateMovieCommand command)
        {
            if (command == null || command.Id <= 0)
                return BadRequest(new { success = false, message = "Geçersiz Film bilgisi." });

            try
            {
                await _updateMovieCommandHandler.Handle(command);
                return Ok(new { success = true, message = "Film başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Film güncellenirken hata oluştu.", error = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest(new { success = false, message = "Geçersiz Film ID." });

            try
            {
                await _removeMovieCommandHandler.Handle(new RemoveMovieCommand(id));
                return Ok(new { success = true, message = "Film başarıyla silindi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Film silinirken hata oluştu.", error = ex.Message });
            }
        }
    }
}
