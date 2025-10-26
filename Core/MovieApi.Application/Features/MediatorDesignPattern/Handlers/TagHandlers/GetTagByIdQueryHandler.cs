using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviApi.Domain.Entities.Enum;
using MovieApi.Application.Features.MediatorDesignPattern.Queries.TagQuery;
using MovieApi.Application.Features.MediatorDesignPattern.Results.TagResult;
using MovieApi.Persistence.Context;

namespace MovieApi.Application.Features.MediatorDesignPattern.Handlers.TagHandlers
{
    public class GetTagByIdQueryHandler : IRequestHandler<GetTagByIdQuery, GetTagByIdQueryResult>
    {
        private readonly MovieContext _context;

        public GetTagByIdQueryHandler(MovieContext context)
        {
            _context = context;
        }

        public async Task<GetTagByIdQueryResult> Handle(GetTagByIdQuery request, CancellationToken cancellationToken)
        {
            var values = await _context.Tags.AsNoTracking().FirstOrDefaultAsync(x=>x.Status ==DataStatus.Active && x.Id == request.Id, cancellationToken);

            if (values == null)
                return new GetTagByIdQueryResult();

            return new GetTagByIdQueryResult
            {
                Title = values.Title,
                CreatedAt = values.CreatedAt,
                UpdatedAt = values.UpdatedAt,
                Status = values.Status
            };
        }
    }
}
