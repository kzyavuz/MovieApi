using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviApi.Domain.Entities.Enum;
using MovieApi.Application.Features.MediatorDesignPattern.Commands.CastCommand;
using MovieApi.Persistence.Context;

namespace MovieApi.Application.Features.MediatorDesignPattern.Handlers.CastHandlers
{
    public class RemoveCastCommandHandler : IRequestHandler<RemoveCastCommand>
    {
        private readonly MovieContext _context;

        public RemoveCastCommandHandler(MovieContext context)
        {
            _context = context;
        }

        public async Task Handle(RemoveCastCommand request, CancellationToken cancellationToken)
        {
            var values = await _context.Casts.FirstOrDefaultAsync(x=>x.Status != DataStatus.Deleted && x.Id == request.Id , cancellationToken);

            if (values == null)
            {
                throw new Exception("Silinecek Cast bulunamadı");
            }

            values.Status = DataStatus.Deleted;
            values.DeletedAt = DateTime.Now;

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
