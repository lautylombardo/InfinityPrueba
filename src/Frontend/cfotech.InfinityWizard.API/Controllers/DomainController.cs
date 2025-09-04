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
public class DomainController : AbstractController<DomainController>
{
	private readonly IService<TenantUser> _service;

	public DomainController(
		ILogger<DomainController> logger, 
		IConfiguration configuration,
        IConfigurationServices configurationServices, 
		IMapper mapper, 
		IService<TenantUser> service) 
		: base(configuration, configurationServices, logger, mapper)
	{
		this._service = service;
		this._service.PriorityLevel = configurationServices.PriorityLevel();
	}

	[Authorize, HttpGet("v1/N8N")]
	public async Task<ApiResponse<List<TenantUserDto>>> N8N()
	{
		try
		{
            var userId = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
            var Email = User.Claims.FirstOrDefault(c => c.Type == "Email")?.Value;
			_service.SetCurrentUser(userId!, Email!);

            
			return ApiResponse<List<TenantUserDto>>.Failure(HttpStatusCode.NotFound, ResponseConstants.NotFound);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, ex.Message);
			return ApiResponse<List<TenantUserDto>>.Failure(HttpStatusCode.BadRequest, ResponseConstants.BadRequest);
		}
	}

	[Authorize, HttpGet("v1/Flowise")]
	public async Task<ApiResponse<TenantUserDto>> Flowise(Guid id)
	{
		try
		{
            var userId = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
            var Email = User.Claims.FirstOrDefault(c => c.Type == "Email")?.Value;
            _service.SetCurrentUser(userId!, Email!);

			return ApiResponse<TenantUserDto>.Failure(HttpStatusCode.NotFound, ResponseConstants.NotFound);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, ex.Message);
			return ApiResponse<TenantUserDto>.Failure(HttpStatusCode.BadRequest, ResponseConstants.BadRequest);
		}
	}

    [Authorize, HttpGet("v1/Langfuse")]
    public async Task<ApiResponse<TenantUserDto>> Langfuse(Guid id)
    {
        try
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
            var Email = User.Claims.FirstOrDefault(c => c.Type == "Email")?.Value;
            _service.SetCurrentUser(userId!, Email!);

            return ApiResponse<TenantUserDto>.Failure(HttpStatusCode.NotFound, ResponseConstants.NotFound);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return ApiResponse<TenantUserDto>.Failure(HttpStatusCode.BadRequest, ResponseConstants.BadRequest);
        }
    }
}