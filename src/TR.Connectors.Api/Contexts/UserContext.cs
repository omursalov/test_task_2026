using Microsoft.EntityFrameworkCore;
using TR.Connectors.Api.Entities;

namespace TR.Connectors.Api.Contexts
{
    public class UserContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public UserContext()
        {
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=Data/Avanpost.db");
        }
    }
}