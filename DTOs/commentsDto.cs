using System.Text.Json.Serialization;

namespace Backend.DTOs
{
    public class commentsDto
    {
        public class CreateCommentDto
        {
            [JsonPropertyName("comment")]
            public string Comment { get; set; }
        }

        public class CommentDto
        {
            [JsonPropertyName("id")]
            public int Id { get; set; }

            [JsonPropertyName("comment")]
            public string Comment { get; set; }

            [JsonPropertyName("user")]
            public UserDto User { get; set; }

            [JsonPropertyName("created_at")]
            public DateTime CreatedAt { get; set; }
        }
    }
}