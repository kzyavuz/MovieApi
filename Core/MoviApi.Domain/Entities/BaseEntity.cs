using MoviApi.Domain.Entities.Enum;

namespace MoviApi.Domain.Entities
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime DeletedAt { get; set; }
        public DataStatus Status { get; set; } = DataStatus.Active;
    }
}
