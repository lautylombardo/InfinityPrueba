using cfotech.InfinityWizard.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace cfotech.InfinityWizard.Infrastructure.Entities
{
    public class TenantIntegration : BaseAuditableEntity
    {
        public Guid TenantId { get; set; }
        public string Type { get; set; } = string.Empty;
        public string ApiUrl { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public JsonDocument Metadata { get; set; } = null!;

        public virtual Tenant Tenant { get; set; } = null!;
    }
}
