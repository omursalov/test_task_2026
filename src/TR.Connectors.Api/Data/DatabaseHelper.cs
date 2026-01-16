using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TR.Connectors.Api.Contexts;

namespace TR.Connectors.Api.Data
{
    public static class DatabaseHelper
    {
        private static IList<Type> _dbContextTypes = new List<Type>
        {
            typeof(UserContext),
            typeof(RoleContext),
            typeof(PermissionContext),
            typeof(RightsContext)
        };

        public static void AddDbContexts(this IServiceCollection serviceCollection)
        {
            foreach (var type in _dbContextTypes)
            {
                serviceCollection.AddTransient(type);
            }
        }

        public static void Migrate()
        {
            foreach (var type in _dbContextTypes)
            {
                var dbContext = (DbContext)Activator.CreateInstance(type);
                dbContext.Database.Migrate();
                dbContext.Dispose();
            }
        }
    }
}