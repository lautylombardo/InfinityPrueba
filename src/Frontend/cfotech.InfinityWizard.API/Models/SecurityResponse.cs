using pfr.poc.Common.DTOs;

namespace cfotech.InfinityWizard.api.Models
{
    public class SecurityResponse
    {
        public string Type { get; set; } = "Bearer";
        public string Token { get; set; } = string.Empty;
        public int Expiration { get; set; }
        public TenantUserDto User { get; set; } = new TenantUserDto();
    }
}
