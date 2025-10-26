using MediatR;
using MovieApi.Application.Features.MediatorDesignPattern.Results.CastResult;

namespace MovieApi.Application.Features.MediatorDesignPattern.Queries.CastQueries
{
    public class GetCastQuery: IRequest<List<GetCastQueryResult>>
    {
    }
}
