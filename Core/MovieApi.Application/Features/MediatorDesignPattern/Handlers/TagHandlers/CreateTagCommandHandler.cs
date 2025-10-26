using MediatR;
using MoviApi.Domain.Entities;
using MovieApi.Application.Features.MediatorDesignPattern.Commands.TagCommand;
using MovieApi.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieApi.Application.Features.MediatorDesignPattern.Handlers.TagHandlers
{
    public class CreateTagCommandHandler : IRequestHandler<CreateTagCommand>
    {
        private readonly MovieContext _context;

        public CreateTagCommandHandler(MovieContext context)
        {
            _context = context;
        }
        public async Task Handle(CreateTagCommand request, CancellationToken cancellationToken)
        {
            var data = new Tag
            {
                Title = request.Title
            };

            _context.Tags.Add(data);

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
