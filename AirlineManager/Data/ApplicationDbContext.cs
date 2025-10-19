using AirlineManager.Models;
using Microsoft.EntityFrameworkCore;

namespace AirlineManager.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Entity sets for localization
        public DbSet<Language> Languages { get; set; }
        public DbSet<Translation> Translations { get; set; }

    }
}
