using System.Reflection.Metadata;
using Lozeh.Domain.Guards;

namespace Lozeh.Domain.Entities
{
    public class PostEntity
    {
        public const int MAX_CONTENT_LENGTH = 500;

        private long _id;
        public long Id { get => _id; }

        private string _content = string.Empty;
        public string Content { 
            get=> _content;
            set
            {
                int length = string.IsNullOrWhiteSpace(value)? 0 : value.Length;

                if(length == 0 || length > MAX_CONTENT_LENGTH)
                {
                    throw new ArgumentException($"The post content length is {length} and it must be between 1 and {MAX_CONTENT_LENGTH}");
                }
                _content = value;
            } }

        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        private PostEntity() { }

        public PostEntity(string content, DateTime nowUtc)
        {
            DateGuard.Validate(nowUtc);

            Content = content;
            CreatedAt = nowUtc;
        }

        public void UpdateContent(string content, DateTime nowUtc)
        {
            DateGuard.Validate(nowUtc);

            var lastTimestamp = UpdatedAt ?? CreatedAt;

            if (nowUtc < lastTimestamp)
                throw new ArgumentException("Update time cannot precede creation or the previous update.");

            if (content == Content)
                return;

            Content = content;
            UpdatedAt = nowUtc;
        }

    }
}