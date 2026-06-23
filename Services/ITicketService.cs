using Helpdesk.Data;
using Helpdesk.DTOs;
using Helpdesk.Models;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Services
{
    public interface ITicketService
    {
        Task<List<Ticket>> GetAllAsync(TicketStatus? status, TicketPriority? priority);
        Task<Ticket?> GetByIdAsync(int id);
        Task<Ticket> CreateAsync(CreateTicketDto dto);
        Task<Ticket?> UpdateAsync(int id, UpdateTicketDto dto);
        Task<bool> DeleteAsync(int id);
    }

    public class TicketService : ITicketService
    {
        private readonly AppDbContext _context;
        public TicketService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Ticket> CreateAsync(CreateTicketDto dto)
        {
            var ticket = new Ticket
            { 
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                Status = TicketStatus.New,
                CreatedAt = DateTime.UtcNow,
                AuthorId = dto.AuthorId,
                AssigneeId = null
            };
            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
            return ticket;

        }

        public async Task<bool> DeleteAsync(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
                return false;

            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Ticket>> GetAllAsync(TicketStatus? status, TicketPriority? priority)
        {
            var query = _context.Tickets.AsQueryable();

            if (status != null)
                query = query.Where(t => t.Status == status);
            if (priority != null)
                query = query.Where(t => t.Priority == priority);
            return await query.ToListAsync();
        }

        public async Task<Ticket?> GetByIdAsync(int id)
        {
            return await _context.Tickets.FindAsync(id);
        }

        public async Task<Ticket?> UpdateAsync(int id, UpdateTicketDto dto)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
                return null;

            ticket.Title = dto.Title;
            ticket.Description = dto.Description;
            ticket.Priority = dto.Priority;
            ticket.Status = dto.Status;
            ticket.AssigneeId = dto.AssigneeId;
            
            await _context.SaveChangesAsync();
            return ticket;
        }
    }

}
