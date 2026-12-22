using Microsoft.EntityFrameworkCore;

namespace ClientSide.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=Cinema;Username=postgres;Password=admin");
        }

        public DbSet<Seat> Seats { get; set; }
        public DbSet<Auditorium> Auditoriums { get; set; }
        public DbSet<Film> Films { get; set; }
    }
}
