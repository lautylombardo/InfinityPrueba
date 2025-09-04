using cfotech.InfinityWizard.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cfotech.InfinityWizard.Infrastructure.Entities
{
    public class Suscription : BaseAuditableEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal AnnualDiscount { get; set; }
        public int MaxUsers { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual ICollection<TenantSuscription> TenantSuscriptions { get; set; } = new List<TenantSuscription>();
    }
}
