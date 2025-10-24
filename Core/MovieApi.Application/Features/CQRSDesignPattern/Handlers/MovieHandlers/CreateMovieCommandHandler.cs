using MoviApi.Domain.Entities;
using MovieApi.Application.Features.CQRSDesignPattern.Commands.MovieCommands;
using MovieApi.Persistence.Context;

namespace MovieApi.Application.Features.CQRSDesignPattern.Handlers.MovieHandlers
{
    public class CreateMovieCommandHandler
    {
        private readonly MovieContext _context;

        public CreateMovieCommandHandler(MovieContext context)
        {
            _context = context;
        }

        public async void Handle(CreateMovieCommand command)
        {
            var newMovie = new Movie
            {
                Title = command.Title,
                CoverImageUrl = command.CoverImageUrl,
                Rating = command.Rating,
                Desctiption = command.Desctiption,
                Duration = command.Duration,
                ReleaseDate = command.ReleaseDate,
                CreatedAt = command.CreatedAt,
                Status = command.Status
            };

            await _context.Movies.AddAsync(newMovie);
            await _context.SaveChangesAsync();
        }
    }
}
