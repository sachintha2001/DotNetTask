using Microsoft.EntityFrameworkCore;
using DotNetTask.Server.Models;

namespace DotNetTask.Server.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<DashboardItem> DashboardData { get; set; }
        public DbSet<UserSession> UserSessions { get; set; }
    }
}
