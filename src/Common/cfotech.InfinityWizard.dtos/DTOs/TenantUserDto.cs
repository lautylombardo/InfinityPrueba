using cfotech.InfinityWizard.dtos;

namespace pfr.poc.Common.DTOs
{
    public class TenantUserDto : BaseDto
    {
        public Guid TenantId { get; set; }

        public string Name { get; set; } = null!;

        public string Email { get; set; } = null!;

        public bool IsActive { get; set; }

        List<string> Permissions { get; set; } = new List<string>();
    }
}
