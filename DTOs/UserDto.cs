using System.Text.Json.Serialization;

namespace Backend.DTOs
{
    public class UserDto
    {
        public int id { get; set; }
        public string name { get; set; }
        public string email { get; set; }

        public RoleDto role { get; set; }

        [JsonPropertyName("created_at")]
        public DateTime created_at { get; set; }
    }
}
