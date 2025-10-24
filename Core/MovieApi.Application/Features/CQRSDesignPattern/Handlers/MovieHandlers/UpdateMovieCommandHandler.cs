using MovieApi.Application.Features.CQRSDesignPattern.Commands.MovieCommands;
using MovieApi.Persistence.Context;

namespace MovieApi.Application.Features.CQRSDesignPattern.Handlers.MovieHandlers
{
    public class UpdateMovieCommandHandler
    {
        private readonly MovieContext _context;
        public UpdateMovieCommandHandler(MovieContext context)
        {
            _context = context;
        }
        public async Task Handle(UpdateMovieCommand command)
        {
            var value = await _context.Movies.FindAsync(command.Id);

            if (value != null)
            {
                value.Title = command.Title;
                value.CoverImageUrl = command.CoverImageUrl;
                value.Rating = command.Rating;
                value.Description = command.Description;
                value.Duration = command.Duration;
                value.ReleaseDate = command.ReleaseDate;
                value.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();
            }
        }
    }
}
