using AutoMapper;
using cfotech.InfinityWizard.api.Constants;
using cfotech.InfinityWizard.api.Controllers.Abstract;
using cfotech.InfinityWizard.api.Models;
using cfotech.InfinityWizard.dtos.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using pfr.poc.Application.Common.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace pfr.poc.webapi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthenticationController : AbstractController<AuthenticationController>
{
    private readonly AuthenticationServices _service;

    public AuthenticationController(
        ILogger<AuthenticationController> logger,
        IConfiguration configuration,
        IConfigurationServices configurationServices,
        IMapper mapper,
        AuthenticationServices service)
        : base(configuration, configurationServices, logger, mapper)
    {
        _service = service;
    }

    [HttpGet("v1/Ping")]
    public IActionResult Ping() => Ok("Pong");

    [HttpPost("v1/Login")]
    public async Task<ApiResponse<SecurityResponse>> Login([FromBody] LoginMicrosoftRequest loginRequest)
    {
        try
        {
            var response = await _service.LoginMicrosoft(loginRequest);

            if (response is null)
                return ApiResponse<SecurityResponse>.Failure(System.Net.HttpStatusCode.Unauthorized, ResponseConstants.Unauthorized);

            var claims = new[] {
                new Claim("UserId", response.Id.ToString()),
                new Claim("Email", response.Email.ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, loginRequest.Username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(SettingsConstants.TokenType, SettingsConstants.Admin)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:PrivateKey"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expiration = DateTime.UtcNow.AddHours(1);
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expiration,
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            var tokenResponse = new SecurityResponse
            {
                Type = "Bearer",
                Token = tokenString,
                Expiration = (int)TimeSpan.FromHours(1).TotalSeconds,
                User = response
            };

            return ApiResponse<SecurityResponse>.Success(tokenResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            return ApiResponse<SecurityResponse>.Failure(System.Net.HttpStatusCode.BadRequest, ex.Message);
        }
    }
}