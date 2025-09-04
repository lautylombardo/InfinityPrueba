using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace pfr.poc.webapi.Middleware;

public class TelemetryMiddleware
{
	private readonly RequestDelegate _next;
	private readonly ILogger<TelemetryMiddleware> _logger;

	public TelemetryMiddleware(RequestDelegate next, ILogger<TelemetryMiddleware> logger)
	{
		_next = next;
		_logger = logger;
	}

	public async Task InvokeAsync(HttpContext context)
	{
		var startTime = DateTime.UtcNow;

		await _next(context);

		var elapsed = DateTime.UtcNow - startTime;

		var message = $"Request {context.Request.Method} {context.Request.Path} processed in {elapsed.TotalMilliseconds} ms";

		_logger.LogInformation(message);
	}
}
