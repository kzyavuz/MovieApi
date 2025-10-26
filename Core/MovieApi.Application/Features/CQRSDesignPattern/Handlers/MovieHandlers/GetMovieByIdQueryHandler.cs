using Microsoft.EntityFrameworkCore;
using MoviApi.Domain.Entities.Enum;
using MovieApi.Application.Features.CQRSDesignPattern.Queries.MovieQueries;
using MovieApi.Application.Features.CQRSDesignPattern.Results.MovieResult;
using MovieApi.Persistence.Context;

namespace MovieApi.Application.Features.CQRSDesignPattern.Handlers.MovieHandlers
{
    public class GetMovieByIdQueryHandler
    {
        private readonly MovieContext _context;

        public GetMovieByIdQueryHandler(MovieContext context)
        {
            _context = context;
        }

        public async Task<GetMovieByIdQueryResult> Handle(GetMovieByIdQuery query)
        {
            var value = await _context.Movies.AsNoTracking().FirstOrDefaultAsync(x => x.Status == DataStatus.Active && x.Id == query.Id);
            if (value != null)
            {
                return new GetMovieByIdQueryResult
                {
                    Id = value.Id,
                    Title = value.Title,
                    Description = value.Description,
                    ReleaseDate = value.ReleaseDate,
                    Duration = value.Duration,
                    CreatedAt = value.CreatedAt,
                    UpdatedAt = value.UpdatedAt,
                    Status = value.Status
                };
            }
            return null;
        }
    }
}
