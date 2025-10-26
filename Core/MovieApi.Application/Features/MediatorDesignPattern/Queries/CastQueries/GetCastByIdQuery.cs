using MediatR;
using MovieApi.Application.Features.MediatorDesignPattern.Results.CastResult;

namespace MovieApi.Application.Features.MediatorDesignPattern.Queries.CastQueries
{
    public class GetCastByIdQuery : IRequest<GetCastByIdQueryResult>
    {
        public int Id { get; set; }

        public GetCastByIdQuery(int id)
        {
            Id = id;
        }
    }
}
