using cfotech.InfinityWizard.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace cfotech.InfinityWizard.Infrastructure.Entities
{
    public class TenantTaskStatistic : BaseAuditableEntity
    {
        public Guid TenantId { get; set; }
        public Guid TenantIntegrationId { get; set; }
        public JsonDocument JsonData { get; set; } = null!;

        public virtual Tenant Tenant { get; set; } = null!;
        public virtual TenantIntegration TenantIntegration { get; set; } = null!;
    }
}
