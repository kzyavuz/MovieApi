using Microsoft.EntityFrameworkCore;
using MoviApi.Domain.Entities.Enum;
using MovieApi.Application.Features.CQRSDesignPattern.Queries.CategoryQueries;
using MovieApi.Application.Features.CQRSDesignPattern.Results.CategoryResult;
using MovieApi.Persistence.Context;

namespace MovieApi.Application.Features.CQRSDesignPattern.Handlers.CategoryHandlers
{
    public class GetCategoryByIdQueryHandler
    {
        private readonly MovieContext _context;

        public GetCategoryByIdQueryHandler(MovieContext context)
        {
            _context = context;
        }

        public async Task<GetCategoryByIdQueryResult> Handle(GetCategoryByIdQuery query)
        {
            var value = await _context.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.Status == DataStatus.Active && x.Id == query.Id);

            if (value != null)
            {
                return new GetCategoryByIdQueryResult
                {
                    Id = value.Id,
                    CategoryName = value.CategoryName,
                    CreatedAt = value.CreatedAt,
                    UpdatedAt = value.UpdatedAt,
                    Status = value.Status
                };
            }
            return null;
        }
    }
}
