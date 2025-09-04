using AutoMapper;
using cfotech.InfinityWizard.api.Constants;
using cfotech.InfinityWizard.api.Controllers.Abstract;
using cfotech.InfinityWizard.api.Models;
using cfotech.InfinityWizard.Application.Services.Abstract;
using cfotech.InfinityWizard.Infrastructure.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using pfr.poc.Application.Common.Interfaces;
using pfr.poc.Common.DTOs;
using pfr.poc.webapi.Models.Validations;
using System.Net;

namespace pfr.poc.webapi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TenantUserController : AbstractController<TenantUserController>
{
	private readonly IService<TenantUser> _service;

	public TenantUserController(
		ILogger<TenantUserController> logger, 
		IConfiguration configuration,
        IConfigurationServices configurationServices, 
		IMapper mapper, 
		IService<TenantUser> service) 
		: base(configuration, configurationServices, logger, mapper)
	{
		this._service = service;
		this._service.PriorityLevel = configurationServices.PriorityLevel();
	}

	[Authorize, HttpGet("v1/GetAll")]
	public async Task<ApiResponse<List<TenantUserDto>>> GetAll()
	{
		try
		{
            var userId = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
            var Email = User.Claims.FirstOrDefault(c => c.Type == "Email")?.Value;
			_service.SetCurrentUser(userId!, Email!);

            var ls = await this._service.GetAllAsync();

			if (ls == null)
			{
				return ApiResponse<List<TenantUserDto>>.Failure(HttpStatusCode.NotFound, ResponseConstants.NotFound);
			}
			else
			{
				var dtos = _mapper.Map<List<TenantUserDto>>(ls);

                return ApiResponse<List<TenantUserDto>>.Success(dtos);
			}
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, ex.Message);
			return ApiResponse<List<TenantUserDto>>.Failure(HttpStatusCode.BadRequest, ResponseConstants.BadRequest);
		}
	}

	[Authorize, HttpGet("v1/GetById/{id}")]
	public async Task<ApiResponse<TenantUserDto>> GetById(Guid id)
	{
		try
		{
            var userId = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
            var Email = User.Claims.FirstOrDefault(c => c.Type == "Email")?.Value;
            _service.SetCurrentUser(userId!, Email!);

            var result = await this._service.GetByIdAsync(id);

			if (result == null)
			{
				return ApiResponse<TenantUserDto>.Failure(HttpStatusCode.NotFound, ResponseConstants.NotFound);
			}
			else
			{
				var dto = _mapper.Map<TenantUserDto>(result);
				return ApiResponse<TenantUserDto>.Success(dto);
			}
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, ex.Message);
			return ApiResponse<TenantUserDto>.Failure(HttpStatusCode.BadRequest, ResponseConstants.BadRequest);
		}
	}

	[Authorize(Policy = SettingsConstants.AdminPolicy), HttpPost("v1/Create")]
	public async Task<ApiResponse<TenantUserDto>> Create([FromBody] TenantUserDto model)
	{
		try
		{
            var userId = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
            var Email = User.Claims.FirstOrDefault(c => c.Type == "Email")?.Value;
            _service.SetCurrentUser(userId!, Email!);

            if (ValidatorViewHandler<TenantUserDto>.IsValid(model))
			{
				var result = _mapper.Map<TenantUser>(model);

				var id = await this._service.CreateAsync(result);

				if (string.IsNullOrEmpty(id))
				{
					return ApiResponse<TenantUserDto>.Failure(HttpStatusCode.BadRequest, ResponseConstants.BadRequest);
				}
				 
				model.Id = Guid.Parse(id);
			}
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, ex.Message);
			return ApiResponse<TenantUserDto>.Failure(HttpStatusCode.BadRequest, ResponseConstants.BadRequest);
		}

		return ApiResponse<TenantUserDto>.Success(model);
	}
}