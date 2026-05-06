using Microsoft.EntityFrameworkCore;
using mtproto_panel_domain.Context;
using mtproto_panel_domain.Dto;
using mtproto_panel_domain.Extensions;
using mtproto_panel_domain.Models.TelemtDB;
using System.Security.Cryptography;

namespace mtproto_panel_domain.Services
{
    public class UserService(AppDbContext db)
    {
        public readonly AppDbContext db = db;

        public async Task<List<User>> GetAllAsync()
            => await db.Users.ToListAsync();

        public async Task<User> CreateAsync(CreateUserDto user)
        {
            var newUser = user.ToEntity();
            var added = db.Users.Add(newUser);
            await db.SaveChangesAsync();
            return added.Entity;
        }

        public async Task<int> DeleteAsync(long id)
        {
            var user = await db.Users.FindAsync(id);
            if (user == null) return 0;

            db.Users.Remove(user);
            return await db.SaveChangesAsync();
        }
        public async Task<User?> UpdateAsync(long id, UpdateUserDto updated)
        {
            var user = await db.Users.FindAsync(id);
            if (user == null) return null;

            user.MaxIps = updated.MaxIps;
            user.ExpireAt = updated.ExpireAt;
            user.IsActive = updated.IsActive;
            await db.SaveChangesAsync();
            return user;
        }
        public async Task<User?> GetUserById(long id)
        {
            return await db.Users.FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}
