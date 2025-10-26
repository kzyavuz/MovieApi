using MediatR;

namespace MovieApi.Application.Features.MediatorDesignPattern.Commands.TagCommand
{
    public class UpdateTagCommand: IRequest
    {
        public int Id { get; set; }
        public string Title { get; set; }
    }
}
