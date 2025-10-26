using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviApi.Domain.Entities.Enum;
using MovieApi.Application.Features.MediatorDesignPattern.Commands.TagCommand;
using MovieApi.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieApi.Application.Features.MediatorDesignPattern.Handlers.TagHandlers
{
    public class RemoveTagCommandHandler : IRequestHandler<RemoveTagCommand>
    {
        private readonly MovieContext _context;

        public RemoveTagCommandHandler(MovieContext context)
        {
            _context = context;
        }

        public async Task Handle(RemoveTagCommand request, CancellationToken cancellationToken)
        {
            var result = await _context.Tags.FirstOrDefaultAsync(x => x.Status != DataStatus.Deleted && x.Id == request.Id, cancellationToken);

            if (result == null)
            {
                throw new Exception("Silinecek Tag bulunamadı");
            }
            
            result.DeletedAt = DateTime.Now;
            result.Status = DataStatus.Deleted;

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
