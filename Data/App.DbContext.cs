using Microsoft.EntityFrameworkCore;
using Personalisatie_etentje.Models;

namespace Personalisatie_etentje.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<DinerOption> DinerOptions { get; set; } = null!;
    }
}
