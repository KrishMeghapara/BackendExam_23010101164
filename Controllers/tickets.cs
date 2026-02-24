using System.Security.Claims;
using Backend.Data;
using Backend.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Backend.DTOs.commentsDto;
using static Backend.DTOs.ticketsDto;

namespace Backend.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class tickets : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;


        public tickets(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);


        [Authorize(Roles = "3,1")]
        [HttpPost]
        public async Task<IActionResult> CreateTicket([FromBody] CreateTicketDto dto)
        {
            if (dto == null) return BadRequest();


            var ticket = new Models.tickets
            {
                title = dto.Title,
                description = dto.Description,
                priority = dto.Priority.ToString(),
                status = Status.OPEN.ToString(),
                createdBy = GetUserId(),
                createdAt = DateTime.UtcNow
            };

            _context.tickets.Add(ticket);
            await _context.SaveChangesAsync();

            var creator = await _context.users.Include(u => u.roles)
                               .FirstOrDefaultAsync(u => u.id == GetUserId());

            TicketDto ticketDto = new TicketDto
            {
                Id = ticket.id,
                Title = ticket.title,
                Description = ticket.description,
                Status = Status.OPEN,
                Priority = Enum.Parse<Priority>(ticket.priority),
                CreatedBy = creator == null ? null : new UserDto
                {
                    id = creator.id,
                    name = creator.name,
                    email = creator.email,
                    role = new RoleDto
                    {
                        Id = creator.roles.id,
                        Name = creator.roles.name
                    },
                    created_at = creator.CreatedAt

                },
                AssignedTo = creator == null ? null : new UserDto
                {
                    id = creator.id,
                    name = creator.name,
                    email = creator.email,
                    role = new RoleDto
                    {
                        Id = creator.roles.id,
                        Name = creator.roles.name
                    },
                    created_at = creator.CreatedAt
                },
                CreatedAt = ticket.createdAt
            };

            return Ok(ticketDto);
        }

        [Authorize(Roles = "1,2,3")] 
        [HttpGet]
        public async Task<IActionResult> GetTickets()
        {
            var userName = User.FindFirstValue(ClaimTypes.Name);
            var roleStr = User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(roleStr))
                return Unauthorized("User or role claim missing.");

            var currentUser = await _context.users.Include(u => u.roles)
                                   .FirstOrDefaultAsync(u => u.name == userName);

            if (currentUser == null)
                return Unauthorized("User not found.");

            IQueryable<Models.tickets> ticketsQuery = _context.tickets
                .Include(t => t.CreatedByUser).ThenInclude(u => u.roles)
                .Include(t => t.AssignedToUser).ThenInclude(u => u.roles);

            // Filter by role
            if (currentUser.role_id == 1) 
            {
               
            }
            else if (currentUser.role_id == 2) 
            {
                ticketsQuery = ticketsQuery.Where(t => t.assignedTo == currentUser.id);
            }
            else if (currentUser.role_id == 3) 
            {
                ticketsQuery = ticketsQuery.Where(t => t.createdBy == currentUser.id);
            }

            var tickets = await ticketsQuery.ToListAsync();

            // Map to DTOs
            var ticketDtos = tickets.Select(t => new TicketDto
            {
                Id = t.id,
                Title = t.title,
                Description = t.description,
                Status = Enum.Parse<Status>(t.status),
                Priority = Enum.Parse<Priority>(t.priority),
                CreatedBy = t.CreatedByUser == null ? null : new UserDto
                {
                    id = t.CreatedByUser.id,
                    name = t.CreatedByUser.name,
                    email = t.CreatedByUser.email,
                    role = t.CreatedByUser.roles == null ? null : new RoleDto
                    {
                        Id = t.CreatedByUser.roles.id,
                        Name = t.CreatedByUser.roles.name
                    },
                    created_at = t.CreatedByUser.CreatedAt
                },
                AssignedTo = t.AssignedToUser == null ? null : new UserDto
                {
                    id = t.AssignedToUser.id,
                    name = t.AssignedToUser.name,
                    email = t.AssignedToUser.email,
                    role = t.AssignedToUser.roles == null ? null : new RoleDto
                    {
                        Id = t.AssignedToUser.roles.id,
                        Name = t.AssignedToUser.roles.name
                    },
                    created_at = t.AssignedToUser.CreatedAt
                },
                CreatedAt = t.createdAt
            }).ToList();

            return Ok(ticketDtos);
        }

        [Authorize(Roles = "1")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var userName = User.FindFirstValue(ClaimTypes.Name);

            if (string.IsNullOrEmpty(userName))
                return Unauthorized("User name claim missing.");

            var currentUser = await _context.users.Include(u => u.roles)
                                   .FirstOrDefaultAsync(u => u.name == userName);

            if (currentUser == null)
                return Unauthorized("User not found.");

            if (currentUser.role_id != 1) 
                return Forbid();

            var ticket = await _context.tickets.FirstOrDefaultAsync(t => t.id == id);

            if (ticket == null)
                return NotFound();

            _context.tickets.Remove(ticket);
            await _context.SaveChangesAsync();

            return NoContent(); 
        }

        [Authorize(Roles = "1,2")] 
        [HttpPost("{id}/assign")]
        public async Task<IActionResult> AssignTicket(int id, [FromBody] ticketsDto.AssignRequestDto dto)
        {
            if (dto == null) return BadRequest();

            var userName = User.FindFirstValue(ClaimTypes.Name);
            if (string.IsNullOrEmpty(userName)) return Unauthorized();

            var currentUser = await _context.users.Include(u => u.roles)
                .FirstOrDefaultAsync(u => u.name == userName);
            if (currentUser == null) return Unauthorized();

            if (currentUser.role_id != 1 && currentUser.role_id != 2) return Forbid();

            var ticket = await _context.tickets
                .Include(t => t.CreatedByUser).ThenInclude(u => u.roles)
                .Include(t => t.AssignedToUser).ThenInclude(u => u.roles)
                .FirstOrDefaultAsync(t => t.id == id);
            if (ticket == null) return NotFound();

            var targetUser = await _context.users.Include(u => u.roles)
                .FirstOrDefaultAsync(u => u.id == dto.UserId);
            if (targetUser == null) return BadRequest("Assignee not found.");

            if (targetUser.role_id != 1 && targetUser.role_id != 2)
                return BadRequest("Cannot assign ticket to this user's role.");

            ticket.assignedTo = targetUser.id;
            await _context.SaveChangesAsync();

            var result = new TicketDto
            {
                Id = ticket.id,
                Title = ticket.title,
                Description = ticket.description,
                Status = Enum.Parse<ticketsDto.Status>(ticket.status),
                Priority = Enum.Parse<ticketsDto.Priority>(ticket.priority),
                CreatedBy = ticket.CreatedByUser == null ? null : new UserDto
                {
                    id = ticket.CreatedByUser.id,
                    name = ticket.CreatedByUser.name,
                    email = ticket.CreatedByUser.email,
                    role = ticket.CreatedByUser.roles == null ? null : new RoleDto
                    {
                        Id = ticket.CreatedByUser.roles.id,
                        Name = ticket.CreatedByUser.roles.name
                    },
                    created_at = ticket.CreatedByUser.CreatedAt
                },
                AssignedTo = targetUser == null ? null : new UserDto
                {
                    id = targetUser.id,
                    name = targetUser.name,
                    email = targetUser.email,
                    role = targetUser.roles == null ? null : new RoleDto
                    {
                        Id = targetUser.roles.id,
                        Name = targetUser.roles.name
                    },
                    created_at = targetUser.CreatedAt
                },
                CreatedAt = ticket.createdAt
            };

            return Ok(result);
        }

        [Authorize(Roles = "1,2")] 
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateTicketStatus(int id, [FromBody] ticketsDto.UpdateStatusDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Status)) return BadRequest();

            var userName = User.FindFirstValue(ClaimTypes.Name);
            if (string.IsNullOrEmpty(userName)) return Unauthorized();

            var currentUser = await _context.users.Include(u => u.roles)
                .FirstOrDefaultAsync(u => u.name == userName);
            if (currentUser == null) return Unauthorized();

            if (currentUser.role_id != 1 && currentUser.role_id != 2) return Forbid();

            var ticket = await _context.tickets
                .Include(t => t.CreatedByUser).ThenInclude(u => u.roles)
                .Include(t => t.AssignedToUser).ThenInclude(u => u.roles)
                .FirstOrDefaultAsync(t => t.id == id);
            if (ticket == null) return NotFound();

            if (!Enum.TryParse<ticketsDto.Status>(dto.Status, true, out var newStatus))
                return BadRequest("Invalid status value.");

            ticket.status = newStatus.ToString();
            await _context.SaveChangesAsync();

            var result = new TicketDto
            {
                Id = ticket.id,
                Title = ticket.title,
                Description = ticket.description,
                Status = newStatus,
                Priority = Enum.Parse<ticketsDto.Priority>(ticket.priority),
                CreatedBy = ticket.CreatedByUser == null ? null : new UserDto
                {
                    id = ticket.CreatedByUser.id,
                    name = ticket.CreatedByUser.name,
                    email = ticket.CreatedByUser.email,
                    role = ticket.CreatedByUser.roles == null ? null : new RoleDto
                    {
                        Id = ticket.CreatedByUser.roles.id,
                        Name = ticket.CreatedByUser.roles.name
                    },
                    created_at = ticket.CreatedByUser.CreatedAt
                },
                AssignedTo = ticket.AssignedToUser == null ? null : new UserDto
                {
                    id = ticket.AssignedToUser.id,
                    name = ticket.AssignedToUser.name,
                    email = ticket.AssignedToUser.email,
                    role = ticket.AssignedToUser.roles == null ? null : new RoleDto
                    {
                        Id = ticket.AssignedToUser.roles.id,
                        Name = ticket.AssignedToUser.roles.name
                    },
                    created_at = ticket.AssignedToUser.CreatedAt
                },
                CreatedAt = ticket.createdAt
            };

            return Ok(result);
        }



    }
}
