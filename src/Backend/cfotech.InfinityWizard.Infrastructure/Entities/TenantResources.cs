    using cfotech.InfinityWizard.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cfotech.InfinityWizard.Infrastructure.Entities
{
    public class TenantResources : BaseAuditableEntity
    {
        public Guid TenantId { get; set; }
        public Guid ResourceId { get; set; }
        
        public string Value { get; set; } = string.Empty;

        public virtual Tenant Tenant { get; set; } = null!;          // AGREGADO 
        public virtual Resource Resource { get; set; } = null!;     // AGREGADO
    }
}
