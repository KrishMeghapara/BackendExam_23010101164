namespace Backend.Models
{
    public class tickets
    {
        public int id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string status { get; set; }
        public string priority { get; set; }
        public int createdBy { get; set; }
        public int? assignedTo { get; set; }
        public DateTime createdAt { get; set; }

        public users CreatedByUser { get; set; }
        public users AssignedToUser { get; set; }
        public ICollection<ticket_comments> Comments { get; set; }
        public ICollection<ticket_status_logs> StatusLogs { get; set; }
    }
}
