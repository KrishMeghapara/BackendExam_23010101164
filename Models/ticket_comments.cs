namespace Backend.Models
{
    public class ticket_comments
    {
    public int Id { get; set; }
    public int TicketId { get; set; }
    public int UserId { get; set; }
    public string Comment { get; set; }
    public DateTime CreatedAt { get; set; }
    public tickets tickets { get; set; }
    public users users { get; set; }

    }
}
