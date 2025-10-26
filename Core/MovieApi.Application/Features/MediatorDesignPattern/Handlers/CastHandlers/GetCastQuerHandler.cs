using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviApi.Domain.Entities.Enum;
using MovieApi.Application.Features.MediatorDesignPattern.Queries.CastQueries;
using MovieApi.Application.Features.MediatorDesignPattern.Results.CastResult;
using MovieApi.Persistence.Context;

namespace MovieApi.Application.Features.MediatorDesignPattern.Handlers.CastHandlers
{
    public class GetCastQuerHandler : IRequestHandler<GetCastQuery, List<GetCastQueryResult>>
    {
        private readonly MovieContext _context;

        public GetCastQuerHandler(MovieContext context)
        {
            _context = context;
        }

        public async Task<List<GetCastQueryResult>> Handle(GetCastQuery request, CancellationToken cancellationToken)
        {
            var dataList = await _context.Casts
                .AsNoTracking()
                .Where(c => c.Status != DataStatus.Deleted)
                .Select(c => new GetCastQueryResult
                {
                    Id = c.Id,
                    Title = c.Title,
                    Name = c.Name,
                    Surname = c.Surname,
                    ImageUrl = c.ImageUrl,
                    OverView = c.OverView,
                    Biography = c.Biography,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    Status = c.Status
                })
                .ToListAsync(cancellationToken);

            return dataList;
        }
    }
}
