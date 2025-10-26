using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviApi.Domain.Entities.Enum;
using MovieApi.Application.Features.MediatorDesignPattern.Queries.CastQueries;
using MovieApi.Application.Features.MediatorDesignPattern.Results.CastResult;
using MovieApi.Persistence.Context;

namespace MovieApi.Application.Features.MediatorDesignPattern.Handlers.CastHandlers
{
    public class GetCastByIdQueryHandler : IRequestHandler<GetCastByIdQuery, GetCastByIdQueryResult>
    {
        private readonly MovieContext _context;

        public GetCastByIdQueryHandler(MovieContext context)
        {
            _context = context;
        }

        public async Task<GetCastByIdQueryResult> Handle(GetCastByIdQuery request, CancellationToken cancellationToken)
        {

            var result = await _context.Casts
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Status == DataStatus.Active && x.Id == request.Id, cancellationToken);

            if (result == null)
                return null; 

            return new GetCastByIdQueryResult
            {
                Id = result.Id,
                Title = result.Title,
                Name = result.Name,
                Surname = result.Surname,
                ImageUrl = result.ImageUrl,
                OverView = result.OverView,
                Biography = result.Biography,
                Status = result.Status,
                CreatedAt = result.CreatedAt,
                UpdatedAt = result.UpdatedAt
            };
        }
    }
}
