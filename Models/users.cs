using System.Data;
using System.Net.Sockets;

namespace Backend.Models
{
    public class users
    {
        public int id { get; set; }
        public string name { get; set; }

        public string email { get; set; }

        public string password { get; set; }

        public int role_id { get; set; }
        public DateTime CreatedAt { get; set; }

        public roles roles { get; set; }
        public ICollection<tickets> CreatedTickets { get; set; }
        public ICollection<tickets> AssignedTickets { get; set; }
        public ICollection<ticket_comments> Comments { get; set; }
        public ICollection<ticket_status_logs> StatusLogs { get; set; }
    }
}
