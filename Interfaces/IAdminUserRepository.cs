
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using api.Dtos.AdminUser;
using api.Models;
using Microsoft.EntityFrameworkCore;
using api.Helpers;
using api.Dtos;
namespace api.Interfaces
{
    public interface IAdminUserRepository
    {
        Task<List<AdminUser>> GetAllAsync();
        Task<AdminUser?> GetByIdAsync(int id);
        Task<AdminUser?> CreateAsync(AdminUser adminUserModel);
        Task<AdminUser?> UpdateAsync(int id, UpdateAdminUserRequestDto updateDto);
        Task<AdminUser?> DeleteAsync(int id);
        Task<AdminUser?> GetByEmailAsync(string email);
        Task<AdminUser?> GetByUsernameAsync(string username);

    }
}