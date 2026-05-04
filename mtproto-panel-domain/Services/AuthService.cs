using Microsoft.EntityFrameworkCore;
using mtproto_panel_domain.Context;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace mtproto_panel_domain.Services
{
    public class AuthService
    {
        private readonly AppDbContext _db;
        private readonly JwtService _jwt;

        public AuthService(AppDbContext db, JwtService jwt)
        {
            _db = db;
            _jwt = jwt;
        }

        public async Task<string> Login(string username, string password)
        {
            var user = await _db.PanelUsers.FirstOrDefaultAsync(x => x.Username == username) ?? throw new Exception("Invalid credentials");
            var valid = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(password))) == user.PasswordHash;
            if (!valid)
                throw new Exception("Invalid credentials");

            return _jwt.GenerateToken(user);
        }
    }
}
