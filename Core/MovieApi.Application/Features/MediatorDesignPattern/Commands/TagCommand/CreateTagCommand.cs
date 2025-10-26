using MediatR;
namespace MovieApi.Application.Features.MediatorDesignPattern.Commands.TagCommand
{
    public class CreateTagCommand: IRequest
    {
        public string Title { get; set; }
    }
}
