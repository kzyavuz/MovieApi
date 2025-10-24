using MoviApi.Domain.Entities.Enum;

namespace MovieApi.Application.Features.CQRSDesignPattern.Commands.CategoryCommands
{
    public class RemoveCategoryCommand
    {
        public int Id { get; set; }
        public DateTime DeletedAt { get; set; }
        public DataStatus Status { get; set; }
    }
}
