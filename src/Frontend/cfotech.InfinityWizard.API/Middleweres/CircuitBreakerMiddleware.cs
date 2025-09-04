using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Polly;

namespace pfr.poc.webapi.Middleware;

public class CircuitBreakerMiddleware
{
	private readonly RequestDelegate _next;
	private readonly ILogger<CircuitBreakerMiddleware> _logger;
	private readonly AsyncPolicy _circuitBreakerPolicy;

	public CircuitBreakerMiddleware(RequestDelegate next, ILogger<CircuitBreakerMiddleware> logger)
	{
		_next = next;
		_logger = logger;
		_circuitBreakerPolicy = Policy
			.Handle<Exception>()
			.CircuitBreakerAsync(2, TimeSpan.FromMinutes(1),
				onBreak: (ex, breakDelay) =>
				{
					var message = $"Circuit broken: {ex.Message}";
					_logger.LogWarning(message);
				},
				onReset: () =>
				{
					_logger.LogInformation("Circuit reset");
				});
	}

	public async Task InvokeAsync(HttpContext context)
	{
		await _circuitBreakerPolicy.ExecuteAsync(async () =>
		{
			await _next(context);
		});
	}
}
