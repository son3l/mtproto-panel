using Microsoft.EntityFrameworkCore;
using mtproto_panel_domain.Models.Panel;
using mtproto_panel_domain.Models.TelemtDB;

namespace mtproto_panel_domain.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<PanelUser> PanelUsers { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
