using cfotech.InfinityWizard.Infrastructure.Context;

namespace cfotech.InfinityWizard.Infrastructure.Entities
{
    public class TenantUserPermission : BaseAuditableEntity
    {
        public Guid TenantUserId { get; set; }
        public Guid PermissionId { get; set; }  
        public Guid RoleId { get; set; }        // AGREGADO 

        public virtual TenantUser TenantUser { get; set; } = null!;
        public virtual Permission Permission { get; set; } = null!;

        public virtual Role Role { get; set; } = null!;     // AGREGADO
    }
}
