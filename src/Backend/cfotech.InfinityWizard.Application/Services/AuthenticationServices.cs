using cfotech.InfinityWizard.Application.Services.Abstract;
using cfotech.InfinityWizard.dtos.Requests;
using cfotech.InfinityWizard.Infrastructure.Entities;
using cfotech.InfinityWizard.Infrastructure.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using pfr.poc.Common.DTOs;

public class AuthenticationServices : AbstractServices<TenantUser>
{
    public AuthenticationServices(
		IUnitOfWork unitOfWork,
		IGenericRepository<TenantUser> repository,
		ILogger<AuthenticationServices> logger,
		IConfiguration configuration)
		: base(unitOfWork, repository, logger)
	{

	}

	public async Task<TenantUserDto?> LoginMicrosoft(LoginMicrosoftRequest loginRequest)
	{
		try
		{
			TenantUser? user = null!;

            if (this.PriorityLevel == ((int)pfr.poc.Domain.Enums.PriorityLevel.High))
            {
                user = (await _unitOfWork.TenantUserRepository.GetByPredicateAsync(x => x.Email == loginRequest.Email)).FirstOrDefault();
            }
            else if (this.PriorityLevel == ((int)pfr.poc.Domain.Enums.PriorityLevel.Low))
            {
				user = (await _repository.GetByPredicateAsync(x => x.Email == loginRequest.Email)).FirstOrDefault();
            }

			if (user == null)
				return null;

            var dto = new TenantUserDto()
			{
				Id = user.Id,
				TenantId = user.TenantId,

                Name = user.Name,
				Email = user.Email,

				IsActive = user.IsActive,
                Created = user.Created,
				CreatedBy = user.CreatedBy,
				LastModified = user.LastModified,
				LastModifiedBy = user.LastModifiedBy
            };

            // TODO: guardar sesion
            //completar con mas datos, etc.

            if (this.PriorityLevel == ((int)pfr.poc.Domain.Enums.PriorityLevel.High))
            {
                // guardar con _unitOfWork
            }
            else if (this.PriorityLevel == ((int)pfr.poc.Domain.Enums.PriorityLevel.Low))
            {
                // guardar con _repository
            }

            return dto;
        }
		catch (Exception ex)
		{
			_logger.LogError(ex, ex.Message);
			throw;
        }
    }

    public async Task<TenantUserDto?> LoginGoogle(LoginGoogleRequest loginRequest)
	{
		await Task.Delay(1);
        throw new NotImplementedException();
    }
}
