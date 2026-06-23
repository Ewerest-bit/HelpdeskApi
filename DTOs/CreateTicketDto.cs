using Helpdesk.Models;

namespace Helpdesk.DTOs
{
    public class CreateTicketDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TicketPriority Priority { get; set; }
        public int AuthorId { get; set; }
    }
}
