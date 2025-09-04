using cfotech.InfinityWizard.Infrastructure.Constants;
using cfotech.InfinityWizard.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cfotech.InfinityWizard.Infrastructure.Entities
{
    public class TenantSuscription : BaseAuditableEntity
    {
        public Guid TenantId { get; set; }
        public Guid SuscriptionId { get; set; }

        public string BillingContactName { get; set; } = string.Empty;
        public string BillingContactEmail { get; set; } = string.Empty;
        public string BillingContactCountryCode { get; set; } = string.Empty;
        public string BillingContactPhone { get; set; } = string.Empty;
        public string BillingAddress { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string OperationalStatus { get; set; } = ModelConstants.OPERATIONAL_STATUS_ACTIVE;
        public bool IsActive { get; set; }

        public virtual Tenant Tenant { get; set; } = null!;
        public virtual Suscription Suscription { get; set; } = null!;

        public TenantSuscription()
        {
            IsActive = StartDate <= DateTime.UtcNow && EndDate > DateTime.UtcNow;
        }
    }
}
