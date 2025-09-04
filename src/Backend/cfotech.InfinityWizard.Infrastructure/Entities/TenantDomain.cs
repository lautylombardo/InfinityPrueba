using cfotech.InfinityWizard.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cfotech.InfinityWizard.Infrastructure.Entities
{
    public class TenantDomain : BaseAuditableEntity
    {
        public Guid TenantId { get; set; }
        public string Domain { get; set; } = null!;
        public bool IsPrimary { get; set; }
        public bool Verified { get; set; }

        public virtual Tenant Tenant { get; set; } = null!;
    }
}
