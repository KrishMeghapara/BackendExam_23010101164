using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Backend.DTOs
{
    public class ticketsDto
    {
        public enum Priority { LOW, MEDIUM, HIGH }
        public enum Status { OPEN, IN_PROGRESS, CLOSED }

        public class CreateTicketDto
        {
            [JsonPropertyName("title")]
            [Required]
            [MinLength(5, ErrorMessage = "Title must be at least 5 characters.")]
            public string Title { get; set; }

            [JsonPropertyName("description")]
            [Required]
            [MinLength(10, ErrorMessage = "Description must be at least 10 characters.")]
            public string Description { get; set; }

            [JsonPropertyName("priority")]
            public ticketsDto.Priority Priority { get; set; }

        }

        public class TicketDto
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public Status Status { get; set; }
            public Priority Priority { get; set; }
            public UserDto CreatedBy { get; set; }
            public UserDto AssignedTo { get; set; }

            [JsonPropertyName("created_at")]
            public DateTime CreatedAt { get; set; }
        }

        public class AssignRequestDto
        {
            [JsonPropertyName("userId")]
            public int UserId { get; set; }
        }

        public class UpdateStatusDto
        {
            [JsonPropertyName("status")]
            public string Status { get; set; } // validate against ticketsDto.Status
        }
    }
}
