using Microsoft.EntityFrameworkCore;

namespace TR.Connectors.Api.Contexts
{
    public class UserContext : DbContext
    {
        public DbSet<object> Messages { get; set; }

        public UserContext()
        {
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=Data/Message.db");
        }
    }
}