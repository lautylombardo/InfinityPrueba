using cfotech.InfinityWizard.Infrastructure.Context;
using cfotech.InfinityWizard.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace pfr.poc.Infrastructure.Repositories;

public class TenantUserRepository : GenericRepository<TenantUser>
{
	public TenantUserRepository(AppDbContext context, ILogger<TenantUserRepository> logger) : base(context, logger)
	{
	}

    public override async Task<TenantUser?> GetByIdAsync(Guid id)
    {
        try
        {
            return await _context.TenantUsers
				.Include(tu => tu.Tenant)
				.FirstOrDefaultAsync(c => c.Id == id);

        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, $"Error in {nameof(GetByIdAsync)}");
            throw;
        }
    }

    public override async Task<List<TenantUser>> GetAllAsync()
	{
		try
		{
			return await _context.TenantUsers
				.Include(tu => tu.Tenant)
                .ToListAsync();

		}
		catch (Exception ex)
		{
			_logger?.LogError(ex, $"Error in {nameof(GetAllAsync)}");
			throw;
		}
	}
}

