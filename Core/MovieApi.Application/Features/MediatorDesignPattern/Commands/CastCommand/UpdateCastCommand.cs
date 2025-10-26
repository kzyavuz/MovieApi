using MediatR;

namespace MovieApi.Application.Features.MediatorDesignPattern.Commands.CastCommand
{
    public class UpdateCastCommand : IRequest
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string ImageUrl { get; set; }
        public string? OverView { get; set; }
        public string? Biography { get; set; }
    }
}
