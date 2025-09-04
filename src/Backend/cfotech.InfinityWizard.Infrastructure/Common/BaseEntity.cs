using System.ComponentModel.DataAnnotations;

namespace cfotech.InfinityWizard.Infrastructure.Context;

public abstract class BaseEntity
{
    public Guid Id { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}
