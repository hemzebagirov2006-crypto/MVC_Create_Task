using _7may2026_FTB_DB_Task3.Models;
using Microsoft.EntityFrameworkCore;

namespace _7may2026_FTB_DB_Task3.DAL
{
    public class DewiDbContext : DbContext
    {
        public DbSet<Dewi> members { get; set; }
        public DewiDbContext(DbContextOptions options) : base(options)
        {
        }

    }
}
