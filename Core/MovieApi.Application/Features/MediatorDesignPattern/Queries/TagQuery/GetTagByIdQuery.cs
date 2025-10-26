using MediatR;
using MovieApi.Application.Features.MediatorDesignPattern.Results.TagResult;

namespace MovieApi.Application.Features.MediatorDesignPattern.Queries.TagQuery
{
    public class GetTagByIdQuery: IRequest<GetTagByIdQueryResult>
    {
        public int Id { get; set; }

        public GetTagByIdQuery(int id)
        {
            Id = id;
        }
    }
}
