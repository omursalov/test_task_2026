using Microsoft.EntityFrameworkCore;
using TR.Connectors.Api.Entities;

namespace TR.Connectors.Api.Contexts
{
    public class RightsContext : DbContext
    {
        public DbSet<Right> Rights { get; set; }

        public RightsContext()
        {
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=Data/Avanpost.db");
        }
    }
}