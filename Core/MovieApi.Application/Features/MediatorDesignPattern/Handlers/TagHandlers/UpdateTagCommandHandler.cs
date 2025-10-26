using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviApi.Domain.Entities.Enum;
using MovieApi.Application.Features.MediatorDesignPattern.Commands.TagCommand;
using MovieApi.Persistence.Context;

namespace MovieApi.Application.Features.MediatorDesignPattern.Handlers.TagHandlers
{
    public class UpdateTagCommandHandler : IRequestHandler<UpdateTagCommand>
    {
        private readonly MovieContext _context;

        public UpdateTagCommandHandler(MovieContext context)
        {
            _context = context;
        }

        public async Task Handle(UpdateTagCommand request, CancellationToken cancellationToken)
        {
            var result = await _context.Tags.FirstOrDefaultAsync(x =>x.Status == DataStatus.Active && x.Id == request.Id, cancellationToken);

            if (result == null)
            {
                throw new Exception("Güncellenecek Tag Bulunamadı");
            }

            result.Title = request.Title;
            result.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}