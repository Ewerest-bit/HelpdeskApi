using Helpdesk.Models;

namespace Helpdesk.DTOs
{
    public class CreateCommentDto
    {
        public string Text { get; set; } = string.Empty;
        public int AuthorId { get; set; }
    }
}
