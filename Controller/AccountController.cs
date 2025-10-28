using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using api.Data;
using api.Mappers;
using api.Dtos.Course;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using api.Dtos.User;
using System.Text;
using api.Interfaces;
using api.Repository;
namespace api.Controller
{
    [Route("/api/v1/accounts/")]
    [ApiController]
    [Produces("application/json")]
    [Consumes("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]

    public class AccountController : ControllerBase
    {
        public static string GenerateToken(User user)
        {
            const string characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            const int length = 20;
            var random = new Random();
            var token = new StringBuilder();

            for (int i = 0; i < length; i++)
            {
                int index = random.Next(characters.Length);
                token.Append(characters[index]);
            }

            return token.ToString();
        }
        private readonly ApplicationDBContext _context;
        private readonly IUserRepository _userRepository;
        public AccountController(ApplicationDBContext context, IUserRepository userRepository)
        {
            _context = context;
            this._userRepository = userRepository;
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid input.");

            var userDtoResponse = await _userRepository.Login(loginDto);

            if (userDtoResponse == null)
                return NotFound("User not found.");

            return Ok(userDtoResponse);
        }
        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Register([FromBody] UserDto userDto)
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var email = userDto.Email.Trim().ToLower();
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email);
                if (existingUser != null)
                {
                    return Conflict(new { error = "Email already exists." });
                }

                // Nếu Role null, rỗng hoặc chỉ có khoảng trắng → mặc định là "student"
                var role = string.IsNullOrWhiteSpace(userDto.Role) ? "student" : userDto.Role.Trim().ToLower();

                var newUser = new User
                {
                    UserId = Guid.NewGuid().ToString(),
                    UserName = userDto.UserName,
                    FullName = userDto.FullName,
                    Email = email,
                    Avatar = userDto.Avatar,
                    Status = "active",
                    Role = role,
                    Token = GenerateToken(new User()),

                    CreatedAt = DateTime.Now.ToString(),
                    lastLogin = DateTime.Now.ToString()
                };

                var passwordHasher = new PasswordHasher<User>();
                newUser.Password = passwordHasher.HashPassword(newUser, userDto.Password);

                await _context.Users.AddAsync(newUser);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(Login), new { id = newUser.UserId }, newUser);
            }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchUser(string id, [FromBody] UserDto userDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == id);
            if (user == null)
            {
                return NotFound("User not found.");
            }

            // Chỉ cập nhật các trường được truyền lên, trường nào không truyền thì giữ nguyên
            if (!string.IsNullOrEmpty(userDto.UserName))
                user.UserName = userDto.UserName;

            if (!string.IsNullOrEmpty(userDto.FullName))
                user.FullName = userDto.FullName;

            if (!string.IsNullOrEmpty(userDto.Avatar))
                user.Avatar = userDto.Avatar;

            if (!string.IsNullOrEmpty(userDto.Status))
                user.Status = userDto.Status;

            if (!string.IsNullOrEmpty(userDto.AdminRole))
                user.AdminRole = userDto.AdminRole;
            if (!string.IsNullOrEmpty(userDto.Role))
                user.Role = userDto.Role;
            if (!string.IsNullOrEmpty(userDto.CreatedAt))
                user.CreatedAt = userDto.CreatedAt;

            if (!string.IsNullOrEmpty(userDto.LastLogin))
                user.lastLogin = userDto.LastLogin;

            if (!string.IsNullOrEmpty(userDto.Password))
            {
                var passwordHasher = new PasswordHasher<User>();
                user.Password = passwordHasher.HashPassword(user, userDto.Password);
            }

            user.Token = GenerateToken(user);

            _context.Update(user);
            await _context.SaveChangesAsync();

            return Ok(new { status = "success" });
        }


        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userRepository.RemoveUserAsync(id);

            if (user != null)
            {

                return Ok(new { status = "success" });
            }
            else
            {
                // Trả về status fail nếu không tìm thấy người dùng
                return NotFound(new { status = "fail", message = "User not found." });
            }
        }
        [HttpGet("user/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Consumes("application/json")]
        public async Task<IActionResult> GetUserById(string id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound("User not found.");
            }

            return Ok(user);
        }
        [HttpGet("users")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Consumes("application/json")]
        public async Task<IActionResult> GetUsersByRole([FromQuery] string role)
        {
            if (string.IsNullOrEmpty(role))
            {
                return BadRequest("Role parameter is required.");
            }

            var users = await _userRepository.GetUsersByRoleAsync(role);

            return Ok(users);
        }
    }
}