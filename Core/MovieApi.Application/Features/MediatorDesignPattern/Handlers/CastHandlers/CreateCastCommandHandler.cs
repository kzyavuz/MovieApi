using MediatR;
using MoviApi.Domain.Entities;
using MovieApi.Application.Features.MediatorDesignPattern.Commands.CastCommand;
using MovieApi.Persistence.Context;

namespace MovieApi.Application.Features.MediatorDesignPattern.Handlers.CastHandlers
{
    public class CreateCastCommandHandler : IRequestHandler<CreateCastCommand>
    {
        private readonly MovieContext _contaxt;

        public CreateCastCommandHandler(MovieContext contaxt)
        {
            _contaxt = contaxt;
        }

        public async Task Handle(CreateCastCommand request, CancellationToken cancellationToken)
        {
            var data = new Cast
            {
                Title = request.Title,
                Name = request.Name,
                Surname = request.Surname,
                ImageUrl = request.ImageUrl,
                OverView = request.OverView,
                Biography = request.Biography
            };

            _contaxt.Casts.Add(data);
            await _contaxt.SaveChangesAsync(cancellationToken);
        }
    }
}

