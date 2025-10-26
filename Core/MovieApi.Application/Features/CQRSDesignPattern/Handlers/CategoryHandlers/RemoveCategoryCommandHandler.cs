using Microsoft.EntityFrameworkCore;
using MoviApi.Domain.Entities.Enum;
using MovieApi.Application.Features.CQRSDesignPattern.Commands.CategoryCommands;
using MovieApi.Persistence.Context;

namespace MovieApi.Application.Features.CQRSDesignPattern.Handlers.CategoryHandlers
{
    public class RemoveCategoryCommandHandler
    {
        private readonly MovieContext _context;

        public RemoveCategoryCommandHandler(MovieContext context)
        {
            _context = context;
        }
        public async Task Handle(RemoveCategoryCommand command)
        {
            var value = await _context.Categories.FirstOrDefaultAsync(x=>x.Status != DataStatus.Deleted && x.Id == command.Id);

            if (value != null)
            {
                value.DeletedAt = DateTime.Now;
                value.Status = DataStatus.Deleted;

                await _context.SaveChangesAsync();
            }
        }
    }
}
