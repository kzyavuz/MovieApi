using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviApi.Domain.Entities.Enum;
using MovieApi.Application.Features.MediatorDesignPattern.Queries.TagQuery;
using MovieApi.Application.Features.MediatorDesignPattern.Results.TagResult;
using MovieApi.Persistence.Context;

namespace MovieApi.Application.Features.MediatorDesignPattern.Handlers.TagHandlers
{
    public class GetTagQueryHandeler : IRequestHandler<GetTagQuery, List<GetTagQueryResult>>
    {
        private readonly MovieContext _contaxt;

        public GetTagQueryHandeler(MovieContext contaxt)
        {
            _contaxt = contaxt;
        }

        public async Task<List<GetTagQueryResult>> Handle(GetTagQuery request, CancellationToken cancellationToken)
        {
            var data = await _contaxt.Tags
                .AsNoTracking()
                .Where(x=>x.Status == DataStatus.Active)
                .Select(t => new GetTagQueryResult
                {
                    Id = t.Id,
                    Title = t.Title,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt,
                    Status = t.Status
                })
                .ToListAsync(cancellationToken);

            return data;
        }
    }
}
