using System.Threading.Tasks;
using System.Collections.Generic;
using api.Models;
using api.Dtos.Course;
using api.Dtos.User;
using api.Interfaces;
using api.Data;
using Microsoft.EntityFrameworkCore;
using api.Mappers;
using System.Linq;
using api.Dtos.Lesson;
using api.Dtos.Enrollment;
using Microsoft.AspNetCore.Identity;
using System.Text;
namespace api.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDBContext _context;
        private readonly PasswordHasher<User> _passwordHasher;

        public UserRepository(ApplicationDBContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
        }
        public async Task<User> GetUserByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email);
        }
        public async Task<User?> AddUserAsync(User user)
        {

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<UserDto> Login(LoginRequestDto loginDto)
        {
            var email = loginDto.Email.Trim().ToLower();
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email);

            if (user == null)
                return null;

            var result = _passwordHasher.VerifyHashedPassword(user, user.Password, loginDto.Password);

            if (result == PasswordVerificationResult.Failed)
                return null;

            var token = GenerateToken(user);

            user.lastLogin = DateTime.Now.ToString();
            await _context.SaveChangesAsync();

            var userDtoResponse = new UserDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                FullName = user.FullName,
                Email = user.Email,
                Password = null!,
                Token = token,
                Avatar = user.Avatar ?? "",
                Status = user.Status,
                Role = user.Role,
                AdminRole = user.AdminRole,
                CreatedAt = user.CreatedAt,
                LastLogin = user.lastLogin
            };

            return userDtoResponse;
        }

        private string GenerateToken(User user)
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

        public async Task<User?> UpdateUserAsync(User user)
        {
            var existingUser = await _context.Users.FindAsync(user.UserId);
            if (existingUser == null)
            {
                return null;
            }
            existingUser.UserName = user.UserName;
            existingUser.FullName = user.FullName;
            existingUser.Email = user.Email;
            existingUser.Password = user.Password;
            existingUser.Token = user.Token;
            existingUser.Avatar = user.Avatar;
            existingUser.Status = user.Status;
            existingUser.Role = user.Role;
            if (user.Role == "admin")
            {
                existingUser.AdminRole = user.AdminRole;
            }
            else
            {
                existingUser.AdminRole = null;
            }
            existingUser.CreatedAt = user.CreatedAt;
            existingUser.lastLogin = user.lastLogin;

            _context.Users.Update(existingUser);
            await _context.SaveChangesAsync();
            return existingUser;
        }
        public async Task<User?> RemoveUserAsync(string userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null)
            {
                return null;
            }
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> GetUserByIdAsync(string s)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserId == s);
        }
        public async Task<List<User>> GetUsersByRoleAsync(string role)
        {
            return await _context.Users
      .Where(u => u.Role.ToLower() == role.ToLower())  // So sánh role mà không phân biệt chữ hoa chữ thường
      .ToListAsync();
        }
        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User?> GetUserByNameAsync(string userName)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName);
        }
        public async Task<UserDto> Register(UserDto registerDto)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == registerDto.Email.ToLower());
            if (existingUser != null)
            {
                return null; // Email đã tồn tại
            }
 var role = string.IsNullOrWhiteSpace(registerDto.Role) ? "student" : registerDto.Role.Trim().ToLower();
            var user = new User
            {
                UserName = registerDto.UserName,
                FullName = registerDto.FullName,
                Email = registerDto.Email,
                Password = _passwordHasher.HashPassword(null, registerDto.Password),
                Avatar = registerDto.Avatar,
                Status = "active",
                Role = role,
                CreatedAt = DateTime.Now.ToString(),
                lastLogin = DateTime.Now.ToString()
            };
             var passwordHasher = new PasswordHasher<User>();
                user.Password = passwordHasher.HashPassword(user, registerDto.Password);
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var token = GenerateToken(user);
            user.Token = token;

            return new UserDto
            {
                UserId = Guid.NewGuid().ToString(),
                UserName = user.UserName,
                FullName = user.FullName,
                Email = user.Email,
                Password = null!,
                Token = GenerateToken(user),
                Avatar = user.Avatar ?? "",
                Status = user.Status,
                Role = "student",
                AdminRole = user.AdminRole,
                CreatedAt = user.CreatedAt,
                LastLogin = user.lastLogin
            };
        }
    }
}
