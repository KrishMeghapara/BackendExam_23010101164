using Backend.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore;


namespace Backend.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class users : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public users(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [Authorize(Roles = "1")]
        [HttpPost()]
        public async Task<IActionResult> Signup([FromBody] signupDto signupDto)
        {

            var role_id = 0;
            if (signupDto.role.Equals("MANAGER"))
            {

                role_id = 1;
            }
            else if (signupDto.role.Equals("SUPPORT"))
            {
                role_id = 2;

            }
            else if (signupDto.role.Equals("USER"))
            {
                role_id = 3;
            }


            // Hash the password (requires BCrypt.Net-Next package) or use IPasswordHasher<T>
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(signupDto.password);

            var user = new Models.users
            {
                name = signupDto.name,
                email = signupDto.email,
                password = passwordHash,
                role_id = role_id
            };

            _context.users.Add(user);
            await _context.SaveChangesAsync();

            var resultDto = new UserDto
            {
                id = user.id,
                name = user.name,
                email = user.email,
                role = new RoleDto { Id = role_id, Name = signupDto.role },
                created_at = user.CreatedAt
            };

            return Ok(resultDto);
        }

        [Authorize(Roles = "1")]
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.users
                .Include(u => u.roles)
                .Select(u => new UserDto
                {
                    id = u.id,
                    name = u.name,
                    email = u.email,
                    role = new RoleDto { Id = u.roles.id, Name = u.roles.name },
                    created_at = u.CreatedAt
                })
                .ToListAsync();
            return Ok(users);


        }
    }
}
