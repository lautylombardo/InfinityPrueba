using cfotech.InfinityWizard.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cfotech.InfinityWizard.Infrastructure.Entities
{
    public class TenantUser : BaseAuditableEntity
    {
        public Guid TenantId { get; set; }
        public Guid RoleId { get; set; }

        public bool IsActive { get; set; } = true;

        public string AzureClientId { get; set; } = string.Empty;
        public string AzureTenantId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string GivenName { get; set; } = string.Empty;
        public string FamilyName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Roles { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public string IdToken { get; set; } = string.Empty;
        public string AccessToken { get; set; } = string.Empty;
        public string EspiresIn { get; set; } = string.Empty;

        public virtual Tenant Tenant { get; set; } = null!;
        public virtual Role Role { get; set; } = null!;

        public virtual ICollection<TenantUserTask> TenantUserTasks { get; set; } = new List<TenantUserTask>();
        public virtual ICollection<TenantUserPermission> TenantUserPermissions { get; set; } = new List<TenantUserPermission>();
        public virtual ICollection<TenantUserSession> TenantUserSessions { get; set; } = new List<TenantUserSession>();
    }
}
