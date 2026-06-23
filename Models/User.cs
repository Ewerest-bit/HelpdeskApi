namespace Helpdesk.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public UserRole Role { get; set; }

        public List<Ticket> Tickets { get; set; }
        public List<Comment> Comments { get; set; }
    }
}
