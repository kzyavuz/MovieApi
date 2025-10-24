namespace MoviApi.Domain.Entities
{
    public class Cast: BaseEntity
    {
        public string Title { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string ImageUrl { get; set; }
        public string? OverView { get; set; }
        public string? Biography { get; set; }
    }
}
