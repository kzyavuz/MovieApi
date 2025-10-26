using MoviApi.Domain.Entities.Enum;

namespace MovieApi.Application.Features.MediatorDesignPattern.Results.CastResult
{
    public class GetCastByIdQueryResult
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string ImageUrl { get; set; }
        public string? OverView { get; set; }
        public string? Biography { get; set; }
        public DataStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
