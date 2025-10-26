using MediatR;

namespace MovieApi.Application.Features.MediatorDesignPattern.Commands.TagCommand
{
    public class RemoveTagCommand: IRequest
    {
        public int Id { get; set; }

        public RemoveTagCommand(int id)
        {
            Id = id;
        }
    }
}
