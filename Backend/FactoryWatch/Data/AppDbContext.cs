using Microsoft.EntityFrameworkCore;

namespace FactoryWatch.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Veritabanındaki tablonun adı 'MachineLogs' olacak
        public DbSet<MachineLog> MachineLogs { get; set; }
    }
}