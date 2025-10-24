using MoviApi.Domain.Entities.Enum;

namespace MovieApi.Application.Features.CQRSDesignPattern.Commands.CategoryCommands
{
    public class UpdateCategoryCommand
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DataStatus Status { get; set; }
    }
}
