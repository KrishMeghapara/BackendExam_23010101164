using System.Net.Sockets;

namespace Backend.Models
{
    public class ticket_status_logs
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public string OldStatus { get; set; } 
        public string NewStatus { get; set; }
        public int? ChangedBy { get; set; }
        public DateTime ChangedAt { get; set; }

        public tickets tickets { get; set; }
        public users ChangedByUser { get; set; }
    }
}
