using Microsoft.EntityFrameworkCore;
using mtproto_panel_domain.Context;
using System.Security.Cryptography;
using System.Text;

namespace mtproto_panel_backend.Extensions
{
    public static class WebAppExtensions
    {
        public static WebApplication AddIfNotExistAdminUser(this WebApplication app)
        {
            string adminPassword = app.Configuration["AdminSettings:Password"] ?? "admin";
            string adminUsername = app.Configuration["AdminSettings:Username"] ?? "admin";
            using var db = app.Services.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.Migrate();
            if (!db.PanelUsers.Any())
            {
                var adminUser = new mtproto_panel_domain.Models.Panel.PanelUser
                {
                    Username = adminUsername,
                    PasswordHash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(adminPassword))),
                    Role = "Admin"
                };
                db.PanelUsers.Add(adminUser);
                db.SaveChanges();
            }
            return app;
        }
    }
}
