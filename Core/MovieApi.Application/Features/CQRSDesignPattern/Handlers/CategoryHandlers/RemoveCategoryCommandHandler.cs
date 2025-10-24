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
        public async void Handle(RemoveCategoryCommand command)
        {
            var value = _context.Categories.Find(command.Id);

            if (value != null)
            {
                value.DeletedAt = command.DeletedAt;
                value.Status = command.Status;

                await _context.SaveChangesAsync();
            }
        }
    }
}
