using cfotech.InfinityWizard.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace cfotech.InfinityWizard.Infrastructure.Entities
{
    public class TenantUserTask : BaseAuditableEntity
    {
        public Guid TenantUserId { get; set; }
        public Guid TentantIntegrationId { get; set; }
        public JsonDocument Payload { get; set; } = null!;
        public JsonDocument Response { get; set; } = null!;
        public string Status { get; set; } = string.Empty;

        public virtual TenantUser TenantUser { get; set; } = null!;
        public virtual TenantIntegration TentantIntegration { get; set; } = null!;
    }
}
