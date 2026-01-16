using Microsoft.EntityFrameworkCore;
using TR.Connectors.Api.Entities;

namespace TR.Connectors.Api.Contexts
{
    public class PermissionContext : DbContext
    {
        public DbSet<Permission> Permissions { get; set; }

        public PermissionContext()
        {
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=Data/Avanpost.db");
        }
    }
}