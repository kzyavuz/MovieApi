using MoviApi.Domain.Entities.Enum;

namespace MovieApi.Application.Features.CQRSDesignPattern.Results.MovieResult
{
    public class GetMovieByIdQueryResult
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string CoverImageUrl { get; set; }
        public decimal Rating { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; }
        public DateTime ReleaseDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DataStatus Status { get; set; }
    }
}
