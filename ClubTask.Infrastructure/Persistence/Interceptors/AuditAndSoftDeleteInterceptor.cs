using ClubTask.Application.Abstractions.Security;
using ClubTask.Domain.Entities;
using ClubTask.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ClubTask.Infrastructure.Persistence.Interceptors;

public sealed class AuditAndSoftDeleteInterceptor(
    TimeProvider clock,
    ICurrentAccount currentAccount)
    : SaveChangesInterceptor
{
    private const string IsDeletedPropertyName = nameof(Club.IsDeleted);

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        ApplyAudit(eventData.Context);

        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ApplyAudit(eventData.Context);

        return ValueTask.FromResult(result);
    }

    private void ApplyAudit(DbContext? context)
    {
        if (context is null)
            return;

        var utcNow = clock.GetUtcNow();
        var accountId = currentAccount.AccountId;

        foreach (var entry in context.ChangeTracker
                     .Entries<AuditableEntity>()
                     .ToList())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    ApplyCreation(entry, utcNow, accountId);
                    break;

                case EntityState.Modified:
                    ApplyUpdate(entry, utcNow, accountId);
                    break;

                case EntityState.Deleted:
                    ApplySoftDelete(entry, utcNow, accountId);
                    break;
            }
        }
    }

    private static void ApplyCreation(
        EntityEntry<AuditableEntity> entry,
        DateTimeOffset utcNow,
        Guid? accountId)
    {
        entry.Entity.CreatedAtUtc = utcNow;
        entry.Entity.CreatedByAccountId = accountId;

        entry.Entity.UpdatedAtUtc = null;
        entry.Entity.UpdatedByAccountId = null;

        entry.Entity.DeletedAtUtc = null;
        entry.Entity.DeletedByAccountId = null;

        entry.Property<bool>(IsDeletedPropertyName).CurrentValue = false;
    }

    private static void ApplyUpdate(
        EntityEntry<AuditableEntity> entry,
        DateTimeOffset utcNow,
        Guid? accountId)
    {
        entry.Property(entity => entity.CreatedAtUtc).IsModified = false;
        entry.Property(entity => entity.CreatedByAccountId).IsModified = false;

        if (entry.State != EntityState.Modified)
            return;

        SetModified(entry.Property(entity => entity.UpdatedAtUtc), utcNow);
        SetModified(entry.Property(entity => entity.UpdatedByAccountId), accountId);
    }

    private static void ApplySoftDelete(
        EntityEntry<AuditableEntity> entry,
        DateTimeOffset utcNow,
        Guid? accountId)
    {
        entry.State = EntityState.Unchanged;

        SetModified(entry.Property<bool>(IsDeletedPropertyName), true);
        SetModified(entry.Property(entity => entity.DeletedAtUtc), utcNow);
        SetModified(entry.Property(entity => entity.DeletedByAccountId), accountId);

        ApplyUpdate(entry, utcNow, accountId);
    }

    private static void SetModified<TProperty>(
        PropertyEntry<AuditableEntity, TProperty> property,
        TProperty value)
    {
        property.CurrentValue = value;
        property.IsModified = true;
    }
}