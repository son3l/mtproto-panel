using Microsoft.EntityFrameworkCore;
using mtproto_panel_domain.Models;

namespace mtproto_panel_domain.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<PanelUser> PanelUsers { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
