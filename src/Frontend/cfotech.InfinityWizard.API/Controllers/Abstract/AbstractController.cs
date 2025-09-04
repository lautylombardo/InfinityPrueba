using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using pfr.poc.Application.Common.Interfaces;

namespace cfotech.InfinityWizard.api.Controllers.Abstract;

public abstract class AbstractController<T> : ControllerBase where T : class
{
    protected readonly IConfiguration _configuration;
    protected readonly IConfigurationServices _configurationServices;
    protected readonly ILogger<T> _logger;
    protected readonly IMapper _mapper;

    protected AbstractController(IConfiguration configuration, IConfigurationServices configurationServices, ILogger<T> logger, IMapper mapper)
    {
        _configuration = configuration;
        _configurationServices = configurationServices;
        _logger = logger;
        _mapper = mapper;
    }
}
