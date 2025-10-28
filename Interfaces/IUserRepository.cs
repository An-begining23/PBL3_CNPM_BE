using System.Collections.Generic;
using System.Threading.Tasks;
using api.Models;
using api.Dtos.User;
using api.Dtos.Course;
namespace api.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> AddUserAsync(User user);
        Task<User?> UpdateUserAsync(User user);
        Task<User?> RemoveUserAsync(string id);
        Task<User?> GetUserByIdAsync(string id);
        Task<User?> GetUserByNameAsync(string email);
        Task<List<User>> GetAllUsersAsync();
        Task<List<User>> GetUsersByRoleAsync(string role);
        Task<UserDto> Login(LoginRequestDto loginDto);
        Task<UserDto> Register(UserDto registerDto);

    }
}