using MoviApi.Domain.Entities.Enum;

namespace MovieApi.Application.Features.CQRSDesignPattern.Commands.MovieCommands
{
    public class RemoveMovieCommand
    {
        public RemoveMovieCommand(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}
