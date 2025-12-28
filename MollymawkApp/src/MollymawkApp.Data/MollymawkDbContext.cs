using Microsoft.EntityFrameworkCore;
using MollymawkApp.Core.Entities;

namespace MollymawkApp.Data
{
    public class MollymawkDbContext : DbContext
    {
        public DbSet<ModuleResult> ModuleResults { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=mollymawk.db");
        }
    }
}
