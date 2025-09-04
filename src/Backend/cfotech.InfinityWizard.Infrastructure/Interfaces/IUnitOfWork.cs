using cfotech.InfinityWizard.Infrastructure.Entities;

namespace cfotech.InfinityWizard.Infrastructure.Interfaces
{
    public interface IUnitOfWork
    {
        TenantUser User { get; set; }
        Task SaveChangesAsync();
		IGenericRepository<TenantUser> TenantUserRepository { get; }

    }
}
