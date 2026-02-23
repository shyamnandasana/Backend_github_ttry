using Demo.DTOs;
using Demo.Models;
using Demo.DTOs;
using Demo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserAPIController : ControllerBase
    {
        private readonly DBContext _context;

        public UserAPIController(DBContext context)
        {
            _context = context;
        }

        // GET: api/userapi
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users
                .Select(u => new UserDisplayDTO
                {
                    UserId = u.UserId,
                    UserName = u.UserName,
                    Email = u.Email,
                    Password = u.Password,
                    Role = u.Role
                })
                .ToListAsync();

            return Ok(users);
        }

        // GET: api/userapi/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _context.Users
                .Where(u => u.UserId == id)
                .Select(u => new UserDisplayDTO
                {
                    UserName = u.UserName,
                    Email = u.Email,
                    Password = u.Password,
                    Role = u.Role
                })
                .FirstOrDefaultAsync();

            if (user == null)
                return NotFound(new { msg = "User not found" });

            return Ok(user);
        }

        // POST: api/userapi
        [HttpPost]
        public async Task<IActionResult> AddNewUser(UserCreateDTO newUser)
        {
            var user = new User
            {
                UserName = newUser.UserName,
                Email = newUser.Email,
                Password = newUser.Password, // implement hash function
                Role = newUser.Role
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }

        // PUT: api/userapi/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UserUpdateDTO updatedUser)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return BadRequest(new { msg = "User not found" });

            user.UserName = updatedUser.UserName;
            user.Email = updatedUser.Email;
            if (!string.IsNullOrEmpty(updatedUser.Password))
            {
                user.Password = (updatedUser.Password);
            }
            user.Role = updatedUser.Role;

            await _context.SaveChangesAsync();
            return Ok(user);
        }

        // DELETE: api/userapi/5
        [HttpDelete("{id}")]    
        public async Task<IActionResult> DeleteUserById(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return BadRequest(new { msg = "User not found" });

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }
    }
}