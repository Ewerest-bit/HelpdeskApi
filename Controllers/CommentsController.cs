using Helpdesk.DTOs;
using Helpdesk.Services;
using Microsoft.AspNetCore.Mvc;

namespace Helpdesk.Controllers
{
    [ApiController]
    [Route("api/tickets/{ticketId}/comments")]
    public class CommentsController: ControllerBase
    {
        private readonly ICommentService _commentService;
        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }
        [HttpGet]
        public async Task<IActionResult> GetByTicket(int ticketId)
        {
            var comments = await _commentService.GetByTicketIdAsync(ticketId);
            return Ok(comments);
        }

        [HttpPost]
        public async Task<IActionResult> Create(int ticketId, CreateCommentDto dto)
        {
            var comment = await _commentService.CreateAsync(ticketId, dto);
            return Ok(comment);
        }
    }
}
