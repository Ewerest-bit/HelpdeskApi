using Helpdesk.Data;
using Helpdesk.DTOs;
using Helpdesk.Models;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Services
{
    public interface ICommentService
    {
        Task<List<Comment>> GetByTicketIdAsync(int id);
        Task<Comment> CreateAsync(int ticketId, CreateCommentDto dto);
    }

    public class CommentService : ICommentService
    {
        private readonly AppDbContext _context;
        public CommentService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Comment> CreateAsync(int ticketId, CreateCommentDto dto)
        {
            var comment = new Comment
            {
                Text = dto.Text,
                AuthorId = dto.AuthorId,
                TicketId = ticketId,
                CreatedAt = DateTime.UtcNow
            };
            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();
            return comment;
        }

        public async Task<List<Comment>> GetByTicketIdAsync(int id)
        {
            return await _context.Comments.Where(t => t.TicketId == id).ToListAsync();
        }
    }
}
