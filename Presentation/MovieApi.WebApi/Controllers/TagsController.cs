using MediatR;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Application.Features.MediatorDesignPattern.Commands.TagCommand;
using MovieApi.Application.Features.MediatorDesignPattern.Queries.TagQuery;
using System.Threading.Tasks;
namespace MovieApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TagsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var values = await _mediator.Send(new GetTagQuery());
            return Ok(new { success = true, message = "Tagler getirildi.", data = values });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest(new { success = false, message = "Geçersiz Tag ID." });

            var Tag = await _mediator.Send(new GetTagByIdQuery(id));

            if (Tag == null)
                return NotFound(new { success = false, message = "Tag bulunamadı." });

            return Ok(new { success = true, message = "Tag bulundu.", data = Tag });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTagCommand command)
        {
            if (command == null || string.IsNullOrWhiteSpace(command.Title))
                return BadRequest(new { success = false, message = "Tag bilgileri eksik." });

            try
            {
                await _mediator.Send(command);
                return Ok(new { success = true, message = "Tag başarıyla eklendi." });
            }
            catch (Exception ex)
            {
                var errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return StatusCode(500, new { success = false, message = "Tag eklenirken bir hata oluştu.", error = errorMessage });
            }
        }


        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateTagCommand command)
        {
            if (command == null || command.Id <= 0)
                return BadRequest(new { success = false, message = "Geçersiz Tag bilgisi." });

            try
            {
                await _mediator.Send(command);
                return Ok(new { success = true, message = "Tag başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Tag güncellenirken hata oluştu.", error = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest(new { success = false, message = "Geçersiz Tag ID." });

            try
            {
                await _mediator.Send(new RemoveTagCommand(id));
                return Ok(new { success = true, message = "Tag başarıyla silindi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Tag silinirken hata oluştu.", error = ex.Message });
            }
        }
    }
}
