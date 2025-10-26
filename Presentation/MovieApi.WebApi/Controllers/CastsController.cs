using MediatR;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Application.Features.MediatorDesignPattern.Commands.CastCommand;
using MovieApi.Application.Features.MediatorDesignPattern.Queries.CastQueries;
using System.Threading.Tasks;
namespace MovieApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CastsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CastsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var values = await _mediator.Send(new GetCastQuery());
            return Ok(new { success = true, message = "Castler getirildi.", data = values });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest(new { success = false, message = "Geçersiz Cast ID." });

            var Cast = await _mediator.Send(new GetCastByIdQuery(id));

            if (Cast == null)
                return NotFound(new { success = false, message = "Cast bulunamadı." });

            return Ok(new { success = true, message = "Cast bulundu.", data = Cast });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCastCommand command)
        {
            if (command == null || string.IsNullOrWhiteSpace(command.Name))
                return BadRequest(new { success = false, message = "Cast bilgileri eksik." });

            try
            {
                await _mediator.Send(command);
                return Ok(new { success = true, message = "Cast başarıyla eklendi." });
            }
            catch (Exception ex)
            {
                var errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return StatusCode(500, new { success = false, message = "Cast eklenirken bir hata oluştu.", error = errorMessage });
            }
        }


        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateCastCommand command)
        {
            if (command == null || command.Id <= 0)
                return BadRequest(new { success = false, message = "Geçersiz Cast bilgisi." });

            try
            {
                await _mediator.Send(command);
                return Ok(new { success = true, message = "Cast başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Cast güncellenirken hata oluştu.", error = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest(new { success = false, message = "Geçersiz Cast ID." });

            try
            {
                await _mediator.Send(new RemoveCastCommand(id));
                return Ok(new { success = true, message = "Cast başarıyla silindi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Cast silinirken hata oluştu.", error = ex.Message });
            }
        }
    }
}
