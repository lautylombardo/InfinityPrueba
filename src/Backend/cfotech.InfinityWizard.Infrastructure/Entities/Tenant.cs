using cfotech.InfinityWizard.Infrastructure.Context;
using System.Text.Json;

namespace cfotech.InfinityWizard.Infrastructure.Entities;

public class Tenant : BaseAuditableEntity
{
    public string TenantCode { get; set; } = string.Empty;
    public string OrganizationName { get; set; } = string.Empty;
    public string LegalName { get; set; } = string.Empty;

    public string Tag { get; set; } = string.Empty;

    public string ContactName { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
    public JsonDocument Metadata { get; set; } = null!;

    public virtual ICollection<TenantDomain> TenantDomains { get; set; } = new List<TenantDomain>();
    public virtual ICollection<TenantSuscription> TenantSuscriptions { get; set; } = new List<TenantSuscription>();
    public virtual ICollection<TenantIntegration> TenantIntegrations { get; set; } = new List<TenantIntegration>();
    public virtual ICollection<TenantResources> TenantResources { get; set; } = new List<TenantResources>(); // modificado (era Resources)
    public virtual ICollection<TenantUser> TenantUsers { get; set; } = new List<TenantUser>();
    public virtual ICollection<TenantTaskStatistic> TenantTaskStatistics { get; set; } = new List<TenantTaskStatistic>();
}
