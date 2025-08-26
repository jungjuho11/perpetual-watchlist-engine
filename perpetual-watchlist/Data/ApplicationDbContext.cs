using Microsoft.EntityFrameworkCore;
using perpetual_watchlist.Models;

namespace perpetual_watchlist.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
        public DbSet<WatchlistItem> WatchlistItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WatchlistItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired();
                entity.Property(e => e.MediaType).IsRequired();
                entity.Property(e => e.TmdbId).IsRequired();
            });
        }
    }
}