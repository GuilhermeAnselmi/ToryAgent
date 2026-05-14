using Microsoft.EntityFrameworkCore;
using ToryAgent.Domain.Entities;

namespace ToryAgent.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<DeviceEntity> Devices { get; set; }
        public DbSet<ScriptEntity> Scripts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DeviceEntity>(b =>
            {
                b.HasIndex(x => x.ApiKey).IsUnique();
            });

            modelBuilder.Entity<ScriptEntity>(b =>
            {
                b.HasIndex(x => x.Script).IsUnique();
            });

            base.OnModelCreating(modelBuilder);
        }

        private void InterceptChangeTrack()
        {
            var entries = ChangeTracker.Entries<AbstractEntityBase>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    entry.Property(x => x.CreatedAt).IsModified = false;
                }
            }
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            InterceptChangeTrack();

            return base.SaveChangesAsync(cancellationToken);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            InterceptChangeTrack();

            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        public override int SaveChanges()
        {
            InterceptChangeTrack();

            return base.SaveChanges();
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            InterceptChangeTrack();

            return base.SaveChanges(acceptAllChangesOnSuccess);
        }
    }
}
