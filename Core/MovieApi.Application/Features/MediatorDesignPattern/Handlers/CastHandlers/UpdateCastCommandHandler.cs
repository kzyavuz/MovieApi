using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviApi.Domain.Entities.Enum;
using MovieApi.Application.Features.MediatorDesignPattern.Commands.CastCommand;
using MovieApi.Persistence.Context;

namespace MovieApi.Application.Features.MediatorDesignPattern.Handlers.CastHandlers
{
    public class UpdateCastCommandHandler : IRequestHandler<UpdateCastCommand>
    {
        private readonly MovieContext _context;

        public UpdateCastCommandHandler(MovieContext context)
        {
            _context = context;
        }

        public async Task Handle(UpdateCastCommand request, CancellationToken cancellationToken)
        {
            var data = await _context.Casts.FirstOrDefaultAsync(x=>x.Status == DataStatus.Active && x.Id == request.Id, cancellationToken);

            if (data == null)
            {
                throw new Exception("Güncellenecek Cast Bilgisi Bulunamadı");
            }

            data.Title = request.Title;
            data.Name = request.Name;
            data.Surname = request.Surname;
            data.ImageUrl = request.ImageUrl;
            data.OverView = request.OverView;
            data.UpdatedAt = DateTime.Now;
            data.Biography = request.Biography;

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
