using Microsoft.EntityFrameworkCore;
using Web_Api.Models;

namespace Web_Api.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Cartoon> Cartoons { get; set; }

        public DbSet<AirBlue> AirBlues { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<Animal> Animals { get; set; }
    }
}