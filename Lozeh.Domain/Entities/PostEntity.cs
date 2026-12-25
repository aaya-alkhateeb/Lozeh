using System.Reflection.Metadata;

namespace Lozeh.Domain.Entities
{
    public class PostEntity
    {
        public long Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public const int MAX_CONTENT_LENGTH = 500;
    }
}