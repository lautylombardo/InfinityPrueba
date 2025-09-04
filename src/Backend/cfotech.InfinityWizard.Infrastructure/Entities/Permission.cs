using cfotech.InfinityWizard.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cfotech.InfinityWizard.Infrastructure.Entities
{
    public class Permission : BaseAuditableEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
        public virtual ICollection<TenantUserPermission> TenantUserPermissions { get; set; } = new List<TenantUserPermission>();
    }
}
