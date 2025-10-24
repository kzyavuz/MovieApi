using MoviApi.Domain.Entities;
using MoviApi.Domain.Entities.Enum;
using MovieApi.Application.Features.CQRSDesignPattern.Commands.CategoryCommands;
using MovieApi.Persistence.Context;

namespace MovieApi.Application.Features.CQRSDesignPattern.Handlers.CategoryHandlers
{
    public class CreateCategoryCommandHandler
    {
        private readonly MovieContext _context;

        public CreateCategoryCommandHandler(MovieContext context)
        {
            _context = context;
        }

        public async Task Handle(CreateCategoryCommand command)
        {
            var newCategory = new Category
            {
                CategoryName = command.CategoryName,
                CreatedAt = DateTime.UtcNow,
                Status = DataStatus.Active
            };
            await _context.Categories.AddAsync(newCategory);
            await _context.SaveChangesAsync();
        }
    }
}
