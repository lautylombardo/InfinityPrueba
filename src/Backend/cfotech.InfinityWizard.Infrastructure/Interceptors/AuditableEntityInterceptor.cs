using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using cfotech.InfinityWizard.Infrastructure.Context;
using cfotech.InfinityWizard.Infrastructure.Entities;
using cfotech.InfinityWizard.Infrastructure.Interfaces;

namespace pfr.poc.Infrastructure.Interceptors
{
    public class AuditableEntityInterceptor : SaveChangesInterceptor
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuditableEntityInterceptor(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            if (eventData.Context is not null)
            {
                TenantUser? _user = _unitOfWork.User;

                UpdateAuditableEntities(eventData.Context, _user);
            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private static void UpdateAuditableEntities(DbContext context, TenantUser _user)
        {
            DateTime utcNow = DateTime.UtcNow;
            var entities = context.ChangeTracker.Entries<BaseAuditableEntity>().ToList();

            foreach (EntityEntry<BaseAuditableEntity> entry in entities)
            {
                if (entry.State == EntityState.Added)
                {
                    SetCurrentTimePropertyValue(
                        entry, nameof(BaseAuditableEntity.Created), utcNow);
                    SetCurrentStringPropertyValue(
                        entry, nameof(BaseAuditableEntity.CreatedBy), _user.Id.ToString());
                }

                if (entry.State == EntityState.Modified)
                {
                    SetCurrentTimePropertyValue(
                        entry, nameof(BaseAuditableEntity.LastModified), utcNow);
                    SetCurrentStringPropertyValue(
                      entry, nameof(BaseAuditableEntity.LastModifiedBy), _user.Id.ToString());
                }
            }

            static void SetCurrentTimePropertyValue(
                EntityEntry entry,
                string propertyName,
                DateTimeOffset utcNow) =>
                entry.Property(propertyName).CurrentValue = utcNow;

            static void SetCurrentStringPropertyValue(
              EntityEntry entry,
              string propertyName,
              string str) =>
              entry.Property(propertyName).CurrentValue = str;
        }
    }
}
