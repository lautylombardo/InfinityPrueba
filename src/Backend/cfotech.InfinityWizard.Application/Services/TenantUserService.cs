using cfotech.InfinityWizard.Application.Services.Abstract;
using cfotech.InfinityWizard.Infrastructure.Entities;
using cfotech.InfinityWizard.Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;
using pfr.poc.Application.Common.Exceptions;

namespace pfr.poc.Application.Services
{
	public class TenantUserService : AbstractServices<TenantUser>
	{
		public TenantUserService(IUnitOfWork unitOfWork, IGenericRepository<TenantUser> repository, ILogger<TenantUserService> logger) 
			: base(unitOfWork, repository, logger)
		{

		}

		public override async Task<List<TenantUser>> GetAllAsync()
		{
			try
			{
				List<TenantUser> ls = null;
				List<TenantUser> lsValid = null;

				if (this.PriorityLevel == ((int)pfr.poc.Domain.Enums.PriorityLevel.High))
				{
					ls = await _unitOfWork.TenantUserRepository.GetAllAsync();
				}
				else if (this.PriorityLevel == ((int)pfr.poc.Domain.Enums.PriorityLevel.Low))
				{
					ls = await _repository.GetAllAsync();
				}

				foreach (var item in ls)
				{
					if (IsValid(item))
					{
						lsValid ??= new List<TenantUser>();
						lsValid.Add(item);
					}
				}

				return lsValid ?? new List<TenantUser>();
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

		public override async Task<TenantUser?> GetByIdAsync(Guid id)
		{
			try
			{
                TenantUser? result = null;

				if (this.PriorityLevel == ((int)pfr.poc.Domain.Enums.PriorityLevel.High))
				{
					result = await _unitOfWork.TenantUserRepository.GetByIdAsync(id);
				}
				else if (this.PriorityLevel == ((int)pfr.poc.Domain.Enums.PriorityLevel.Low))
				{
					result = await _repository.GetByIdAsync(id);
				}

				if (!IsValid(result))
					result = null;

				return result;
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

		public override async Task<string?> CreateAsync(TenantUser model)
		{
			try
			{
				if (this.PriorityLevel == ((int)pfr.poc.Domain.Enums.PriorityLevel.High))
				{
					await _unitOfWork.TenantUserRepository.InsertAsync(model);
					await _unitOfWork.SaveChangesAsync();

					return model.Id.ToString();
				}
				else if (this.PriorityLevel == ((int)pfr.poc.Domain.Enums.PriorityLevel.Low))
				{
					await _repository.InsertAsync(model);
					return model.Id.ToString();
				}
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

			return null;
		}

		public override async Task<bool> UpdateAsync(TenantUser model)
		{
			bool ok = false;

			try
			{
				if (this.PriorityLevel == ((int)pfr.poc.Domain.Enums.PriorityLevel.High))
				{
					_unitOfWork.TenantUserRepository.Update(model);
					await _unitOfWork.SaveChangesAsync();

					ok = true;
				}
				else if (this.PriorityLevel == ((int)pfr.poc.Domain.Enums.PriorityLevel.Low))
				{
					_repository.Update(model);
					ok = true;
				}

				if (!IsValid(model))
					ok = false;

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

		public override async Task<bool> DeleteAsync(Guid id)
		{
			try
			{
				if (this.PriorityLevel == ((int)pfr.poc.Domain.Enums.PriorityLevel.High))
				{
					await _unitOfWork.TenantUserRepository.DeleteAsync(id);
					await _unitOfWork.SaveChangesAsync();
				}
				else if (this.PriorityLevel == ((int)pfr.poc.Domain.Enums.PriorityLevel.Low))
				{
					await _repository.DeleteAsync(id);
				}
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
}
