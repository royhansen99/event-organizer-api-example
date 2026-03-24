using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using EventOrganizerApi.Models;

namespace EventOrganizerApi;

public class AppDb : DbContext
{
    public AppDb(DbContextOptions<AppDb> options) : base(options) { }
    
    public DbSet<User> Users { get; set; } = null!;

    public DbSet<Event> Events { get; set; } = null!;

    public DbSet<EventInput> EventInputs { get; set; } = null!;

    public DbSet<EventInputOption> EventInputOptions { get; set; } = null!;

    public DbSet<EventOption> EventOptions { get; set; } = null!;

    public DbSet<EventOptionCategory> EventOptionCategories { get; set; } = null!;

    public DbSet<Submission> Submissions { get; set; } = null!;

    public DbSet<SubmissionInput> SubmissionInputs { get; set; } = null!;

    public DbSet<SubmissionOption> SubmissionOptions { get; set; } = null!;

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Turn all enum properties into strings when saving/retrieving against DB
        configurationBuilder
            .Properties<Enum>()
            .HaveConversion<string>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
    }

    private void SetAuditStamps()
    {
        var entries = ChangeTracker.Entries<BaseEntity>()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

        foreach (var entityEntry in entries)
        {
            entityEntry.Entity.UpdatedAt = DateTimeOffset.Now;

            if (entityEntry.State == EntityState.Added)
            {
                entityEntry.Entity.CreatedAt = DateTimeOffset.Now;
            }
        }
    }

    // Override SaveChanges() to set UpdatedAt/CreatedAt automatically.
    public override int SaveChanges()
    {
        SetAuditStamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetAuditStamps();
        return base.SaveChangesAsync(cancellationToken);
    }
}