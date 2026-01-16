using Microsoft.EntityFrameworkCore;
using TR.Connectors.Api.Entities;

namespace TR.Connectors.Api.Contexts
{
    public class RoleContext : DbContext
    {
        public DbSet<Role> Roles { get; set; }

        public RoleContext()
        {
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=Data/Avanpost.db");
        }
    }
}