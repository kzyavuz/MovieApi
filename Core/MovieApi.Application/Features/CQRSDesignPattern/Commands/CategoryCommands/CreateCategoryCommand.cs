using MoviApi.Domain.Entities.Enum;

namespace MovieApi.Application.Features.CQRSDesignPattern.Commands.CategoryCommands
{
    public class CreateCategoryCommand
    {
        public string CategoryName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DataStatus Status { get; set; }
    }
}
