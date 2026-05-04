using Microsoft.EntityFrameworkCore;
using mtproto_panel_domain.Context;
using mtproto_panel_domain.Dto;
using mtproto_panel_domain.Models;
using System.Security.Cryptography;

namespace mtproto_panel_domain.Services
{
    public class UserService(AppDbContext db)
    {
        private readonly AppDbContext _db = db;

        public async Task<List<User>> GetAllAsync()
            => await _db.Users.ToListAsync();

        public async Task<User> CreateAsync(CreateUserDto user)
        {
            var newUser = user.ToUser();
            newUser.Secret = GenerateSecret();
            var added = _db.Users.Add(newUser);
            await _db.SaveChangesAsync();
            return added.Entity;
        }

        public async Task DeleteAsync(long id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return;

            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
        }
        public async Task<User?> UpdateAsync(long id, UpdateUserDto updated)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return null;

            user.MaxIps = updated.MaxIps;
            user.ExpireAt = updated.ExpireAt;
            user.IsActive = updated.IsActive;
            await _db.SaveChangesAsync();
            return user;
        }
        private static string GenerateSecret()
        {
            return Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLower();
        }
    }
}
