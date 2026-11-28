using System.Linq.Expressions;
using Laundry.Application.Common.Interfaces;
using Laundry.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Laundry.Infrastructure.Persistence;

public sealed class LaundryDbContext(
    DbContextOptions<LaundryDbContext> options,
    ICurrentUser currentUser,
    TimeProvider timeProvider)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ApplySoftDeleteQueryFilters(modelBuilder);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAuditRules();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ApplyAuditRules();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    /// <summary>
    /// Adds a <c>WHERE IsDeleted = 0</c> filter to every soft-deletable entity.
    /// </summary>
    private static void ApplySoftDeleteQueryFilters(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            // EF Core supports a query filter only on the root of an inheritance hierarchy.
            if (entityType.IsOwned()
                || entityType != entityType.GetRootType()
                || !typeof(ISoftDeletable).IsAssignableFrom(entityType.ClrType))
            {
                continue;
            }

            var parameter = Expression.Parameter(entityType.ClrType, "entity");
            var isDeleted = Expression.Property(parameter, nameof(ISoftDeletable.IsDeleted));
            var filter = Expression.Lambda(Expression.Equal(isDeleted, Expression.Constant(false)), parameter);

            modelBuilder.Entity(entityType.ClrType).HasQueryFilter(filter);
        }
    }

    /// <summary>
    /// Stamps audit columns and turns physical deletes into soft deletes.
    /// </summary>
    private void ApplyAuditRules()
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var userId = currentUser.UserId;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = now;
                    entry.Entity.CreatedBy = userId;
                    break;

                case EntityState.Modified:
                    StampUpdate(entry, now, userId);
                    break;

                case EntityState.Deleted:
                    // Main tables keep history; detail tables are physically deleted and cascade.
                    if (entry.Entity is ISoftDeletable softDeletable)
                    {
                        entry.State = EntityState.Modified;
                        softDeletable.IsDeleted = true;
                        StampUpdate(entry, now, userId);
                    }

                    break;
            }
        }
    }

    private static void StampUpdate(
        Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<BaseEntity> entry,
        DateTime now,
        int? userId)
    {
        entry.Entity.UpdatedAt = now;
        entry.Entity.UpdatedBy = userId;
        entry.Property(entity => entity.CreatedAt).IsModified = false;
        entry.Property(entity => entity.CreatedBy).IsModified = false;
    }
}
