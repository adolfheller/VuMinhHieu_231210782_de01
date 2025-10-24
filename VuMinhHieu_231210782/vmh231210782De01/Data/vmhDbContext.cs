using Microsoft.EntityFrameworkCore;
using vmhMsvDe01.Models;

namespace vmhMsvDe01.Data
{
    public class vmhDbContext : DbContext
    {
        public vmhDbContext(DbContextOptions<vmhDbContext> options) : base(options) { }

        public DbSet<vmhComputer> vmhComputers { get; set; } = null!;
    }
}
