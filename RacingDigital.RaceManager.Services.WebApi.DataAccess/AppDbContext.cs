using Microsoft.EntityFrameworkCore;
using RacingDigital.RaceManager.Services.WebApi.DataAccess.Entities;

namespace RacingDigital.RaceManager.Services.WebApi.DataAccess
{
    /// <summary>
    /// Application database context
    /// </summary>
    public class AppDbContext : DbContext
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Races
        /// </summary>
        public DbSet<Race> Races => Set<Race>();

        /// <summary>
        /// Race results
        /// </summary>
        public DbSet<RaceResult> RaceResults => Set<RaceResult>();

        /// <summary>
        /// Race notes
        /// </summary>
        public DbSet<RaceNote> Notes => Set<RaceNote>();

        /// <summary>
        /// Jockeys
        /// </summary>
        public DbSet<Jockey> Jockeys => Set<Jockey>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Race>()
                .HasMany(r => r.Results)
                .WithOne(rr => rr.Race)
                .HasForeignKey(rr => rr.RaceId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RaceResult>()
                .HasMany(rr => rr.Notes)
                .WithOne(n => n.RaceResult)
                .HasForeignKey(n => n.RaceResultId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RaceResult>()
                .HasOne(rr => rr.Jockey)
                .WithMany()
                .HasForeignKey(rr => rr.JockeyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Jockey>(entity =>
            {
                entity.HasKey(j => j.Id);
                entity.Property(j => j.Name)
                      .IsRequired();

                entity
                .HasMany(j => j.RaceResults)
                .WithOne(r => r.Jockey);
            });
        }
    }
}
