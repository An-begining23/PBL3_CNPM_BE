using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;

using api.Helpers;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;
using api.Dtos.AdminUser;

using api.Dtos.User;
using api.Dtos;
using api.Dtos.Course;


namespace api.Repository
{
    public class AdminUserRepository : IAdminUserRepository
    {
        private readonly ApplicationDBContext _context;
        public AdminUserRepository(ApplicationDBContext context)
        {
            _context = context;
        }
        public async Task<List<AdminUser>> GetAllAsync()
        {
            return await _context.AdminUser.ToListAsync();
        }
        public async Task<AdminUser?> GetByIdAsync(int id)
        {
            return await _context.AdminUser.FirstOrDefaultAsync(x => x.UserId == id.ToString());
        }
        public async Task<AdminUser?> CreateAsync(AdminUser adminUserModel)
        {
            await _context.AdminUser.AddAsync(adminUserModel);
            await _context.SaveChangesAsync();
            return adminUserModel;
        }
        public async Task<AdminUser?> UpdateAsync(int id, UpdateAdminUserRequestDto updateDto)
        {
            var adminUser = await _context.AdminUser.FirstOrDefaultAsync(x => x.UserId == id.ToString());
            if (adminUser == null)
            {
                return null;
            }
            adminUser.UserName = updateDto.UserName;
            adminUser.FullName = updateDto.FullName;
            adminUser.Email = updateDto.Email;
            adminUser.Password = updateDto.Password;
            adminUser.Token = updateDto.Token;
            adminUser.Avatar = updateDto.Avatar;
            adminUser.Status = updateDto.Status;
            adminUser.Role = updateDto.Role;
            adminUser.AdminRole = updateDto.AdminRole;
            adminUser.CreatedAt = updateDto.CreatedAt;
            adminUser.lastLogin = updateDto.lastLogin;
            _context.AdminUser.Update(adminUser);
            await _context.SaveChangesAsync();
            return adminUser;
        }
        public async Task<AdminUser?> DeleteAsync(int id)
        {
            var adminUser = await _context.AdminUser.FirstOrDefaultAsync(x => x.UserId == id.ToString());
            if (adminUser == null)
            {
                return null;
            }
            _context.AdminUser.Remove(adminUser);
            await _context.SaveChangesAsync();
            return adminUser;
        }
        public async Task<AdminUser?> GetByEmailAsync(string email)
        {
            return await _context.AdminUser.FirstOrDefaultAsync(x => x.Email == email);
        }
        public async Task<AdminUser?> GetByUsernameAsync(string username)
        {
            return await _context.AdminUser.FirstOrDefaultAsync(x => x.UserName == username);
        }
        


    }
}