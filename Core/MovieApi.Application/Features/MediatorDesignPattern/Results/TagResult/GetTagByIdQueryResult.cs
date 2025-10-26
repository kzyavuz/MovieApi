using MoviApi.Domain.Entities.Enum;

namespace MovieApi.Application.Features.MediatorDesignPattern.Results.TagResult
{
    public class GetTagByIdQueryResult
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DataStatus Status { get; set; }
    }
}
