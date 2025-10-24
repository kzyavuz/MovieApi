using MoviApi.Domain.Entities.Enum;

namespace MovieApi.Application.Features.CQRSDesignPattern.Commands.MovieCommands
{
    public class RemoveMovieCommand
    {
        public int Id { get; set; }
        public DateTime DeletedAt { get; set; }
        public DataStatus Status { get; set; }
    }
}
