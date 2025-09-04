using cfotech.InfinityWizard.Infrastructure.Entities;
using cfotech.InfinityWizard.Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;
using pfr.poc.Application.Common.Exceptions;

namespace cfotech.InfinityWizard.Application.Services.Abstract;

public abstract class AbstractServices<TEntity> : IService<TEntity> where TEntity : class
{
	protected ILogger _logger;
	protected IGenericRepository<TEntity> _repository;
	protected IUnitOfWork _unitOfWork;

	protected AbstractServices(IUnitOfWork unitOfWork, IGenericRepository<TEntity> repository, ILogger logger)
	{
		_unitOfWork = unitOfWork;
		_repository = repository;
		_logger = logger;
	}

	public int PriorityLevel { get; set; } = 3;

    public virtual bool IsValid(TEntity? model)
	{
		bool ok = false;

		try
		{
			ok = model != null;
			return ok;
		}
        catch (ValidationException ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
        catch (ForbiddenAccessException ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
    }

    public void SetCurrentUser(string id, string email)
    {
        _unitOfWork.User = new TenantUser { Id = Guid.Parse(id), Email = email };
    }

    public virtual async Task<List<TEntity>> GetAllAsync()
	{
		try
		{
			var ls = await _repository.GetAllAsync();

			List<TEntity> lsValid = null;

			foreach (var item in ls)
			{
				if (IsValid(item))
					lsValid.Add(item);
			}

			return lsValid;
		}
        catch (ValidationException ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
        catch (ForbiddenAccessException ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
    }

	public virtual async Task<TEntity?> GetByIdAsync(Guid id)
	{
		try
		{
			var entity = await _repository.GetByIdAsync(id);

			if (IsValid(entity))
				return entity;

			return null;
		}
        catch (ValidationException ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
        catch (ForbiddenAccessException ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
    }

	public virtual async Task<string?> CreateAsync(TEntity model)
	{
		try
		{
			if (IsValid(model))
			{
				await _repository.InsertAsync(model);
				return (string?)model.GetType().GetProperty("Id")?.GetValue(model, null);
			}

			return null;
		}
        catch (ValidationException ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
        catch (ForbiddenAccessException ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
    }

	public virtual async Task<bool> DeleteAsync(Guid id)
	{
		try
		{
			var entity = await _repository.GetByIdAsync(id);

			return true;
		}
        catch (ValidationException ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
        catch (ForbiddenAccessException ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
    }

	public virtual async Task<bool> UpdateAsync(TEntity model)
	{
		try
		{
			_repository.Update(model);

			return true;
		}
        catch (ValidationException ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
        catch (ForbiddenAccessException ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
    }
}
