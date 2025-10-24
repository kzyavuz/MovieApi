namespace MoviApi.Domain.Entities
{
    public class Review: BaseEntity
    {
        public string ReviewComment { get; set; }
        public byte UserRating { get; set; }
    }
}
