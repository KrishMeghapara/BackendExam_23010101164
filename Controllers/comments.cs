using System.Security.Claims;
using Backend.Data;
using Backend.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Backend.DTOs.commentsDto;

namespace Backend.Controllers
{
    [Route("/")]
    [ApiController]
    public class comments : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public comments(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);


        [Authorize(Roles = "1,2,3")]
        [HttpPost("tickets/{id}/comments")]
        public async Task<IActionResult> AddComment(int id, [FromBody] CreateCommentDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Comment))
                return BadRequest("Comment cannot be empty.");

            var userName = User.FindFirstValue(ClaimTypes.Name);

            if (string.IsNullOrEmpty(userName))
                return Unauthorized("User name claim missing.");
            var currentUser = await _context.users.Include(u => u.roles)
                                   .FirstOrDefaultAsync(u => u.name == userName);

            var ticket = await _context.tickets.FirstOrDefaultAsync(t => t.id == id);

            if (ticket == null)
                return NotFound("Ticket not found.");

            bool hasAccess = false;
            if (currentUser.role_id == 1)
            {
                hasAccess = true;

            }
            else if (currentUser.role_id == 2)
            {
                hasAccess = ticket.assignedTo == currentUser.id;

            }
            else if (currentUser.role_id == 3)
            {
                hasAccess = ticket.createdBy == currentUser.id;

            }

            if (!hasAccess)
                return Forbid();

            var comment = new Models.ticket_comments
            {
                TicketId = id,
                UserId = currentUser.id,
                Comment = dto.Comment,
                CreatedAt = DateTime.UtcNow
            };

            _context.ticket_comments.Add(comment);
            await _context.SaveChangesAsync();

            var commentDto = new CommentDto
            {
                Id = comment.Id,
                Comment = comment.Comment,
                User = new UserDto
                {
                    id = currentUser.id,
                    name = currentUser.name,
                    email = currentUser.email,
                    role = currentUser.roles == null ? null : new RoleDto
                    {
                        Id = currentUser.roles.id,
                        Name = currentUser.roles.name
                    },
                    created_at = currentUser.CreatedAt
                },
                CreatedAt = comment.CreatedAt
            };

            return Ok(commentDto);
        }

        [Authorize(Roles = "1,2,3")] 
        [HttpGet("tickets/{id}/comments")]
        public async Task<IActionResult> GetComments(int id)
        {
            var userName = User.FindFirstValue(ClaimTypes.Name);

            if (string.IsNullOrEmpty(userName))
                return Unauthorized("User name claim missing.");

            var currentUser = await _context.users.Include(u => u.roles)
                                   .FirstOrDefaultAsync(u => u.name == userName);

            if (currentUser == null)
                return Unauthorized("User not found.");

            var ticket = await _context.tickets.FirstOrDefaultAsync(t => t.id == id);

            if (ticket == null)
                return NotFound("Ticket not found.");

            bool hasAccess = false;
            if (currentUser.role_id == 1)
            {
                hasAccess = true;

            }
            else if (currentUser.role_id == 2)
            {
                hasAccess = ticket.assignedTo == currentUser.id;

            }
            else if (currentUser.role_id == 3)
            {
                hasAccess = ticket.createdBy == currentUser.id;

            }

            if (!hasAccess)
                return Forbid();

            var comments = await _context.ticket_comments
                .Where(c => c.TicketId == id)
                .Include(c => c.users).ThenInclude(u => u.roles)
                .ToListAsync();

            var commentDtos = comments.Select(c => new CommentDto
            {
                Id = c.Id,
                Comment = c.Comment,
                User = c.users == null ? null : new UserDto
                {
                    id = c.users.id,
                    name = c.users.name,
                    email = c.users.email,
                    role = c.users.roles == null ? null : new RoleDto
                    {
                        Id = c.users.roles.id,
                        Name = c.users.roles.name
                    },
                    created_at = c.users.CreatedAt
                },
                CreatedAt = c.CreatedAt
            }).ToList();

            return Ok(commentDtos);
        }

        [Authorize(Roles = "1,2,3")] 
        [HttpPatch("/comments/{id}")]
        public async Task<IActionResult> UpdateComment(int id, [FromBody] CreateCommentDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Comment))
                return BadRequest("Comment cannot be empty.");

            var userName = User.FindFirstValue(ClaimTypes.Name);

            if (string.IsNullOrEmpty(userName))
                return Unauthorized("User name claim missing.");

            var currentUser = await _context.users.Include(u => u.roles)
                                   .FirstOrDefaultAsync(u => u.name == userName);

            if (currentUser == null)
                return Unauthorized("User not found.");

            var comment = await _context.ticket_comments
                .Include(c => c.users).ThenInclude(u => u.roles)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null)
                return NotFound("Comment not found.");

            bool hasAccess = currentUser.role_id == 1 || comment.UserId == currentUser.id;

            if (!hasAccess)
                return Forbid();

            comment.Comment = dto.Comment;
            _context.ticket_comments.Update(comment);
            await _context.SaveChangesAsync();

            var commentDto = new CommentDto
            {
                Id = comment.Id,
                Comment = comment.Comment,
                User = comment.users == null ? null : new UserDto
                {
                    id = comment.users.id,
                    name = comment.users.name,
                    email = comment.users.email,
                    role = comment.users.roles == null ? null : new RoleDto
                    {
                        Id = comment.users.roles.id,
                        Name = comment.users.roles.name
                    },
                    created_at = comment.users.CreatedAt
                },
                CreatedAt = comment.CreatedAt
            };

            return Ok(commentDto);
        }

        [Authorize(Roles = "1,2,3")] 
        [HttpDelete("/comments/{id}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var userName = User.FindFirstValue(ClaimTypes.Name);

            if (string.IsNullOrEmpty(userName))
                return Unauthorized("User name claim missing.");

            var currentUser = await _context.users.Include(u => u.roles)
                                   .FirstOrDefaultAsync(u => u.name == userName);

            if (currentUser == null)
                return Unauthorized("User not found.");

            var comment = await _context.ticket_comments
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null)
                return NotFound("Comment not found.");

            bool hasAccess = currentUser.role_id == 1 || comment.UserId == currentUser.id;

            if (!hasAccess)
                return Forbid();

            _context.ticket_comments.Remove(comment);
            await _context.SaveChangesAsync();

            return NoContent(); 
        }
    }
}
