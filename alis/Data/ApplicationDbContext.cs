using Microsoft.EntityFrameworkCore;
using alis.Models;
using NetTopologySuite.Geometries;


namespace alis.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Coords> Coords { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Coords>()
                .Property(l => l.Coordinates)
                .HasColumnType("geometry (point)");
        }
    }
}