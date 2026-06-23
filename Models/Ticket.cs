using Microsoft.AspNetCore.Identity;

namespace Helpdesk.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TicketStatus Status { get; set; }
        public TicketPriority Priority { get; set; }
        public DateTime CreatedAt { get; set; }

        public int AuthorId { get; set; }
        public User? Author { get; set; }

        public int? AssigneeId { get; set; }
        public User? Assignee { get; set; }

        public List<Comment> Comments { get; set; } = new();
    }
}
