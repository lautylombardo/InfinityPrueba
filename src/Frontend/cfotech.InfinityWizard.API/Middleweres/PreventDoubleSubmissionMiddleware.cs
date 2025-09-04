using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Collections.Concurrent;

namespace pfr.poc.webapi.Middleware;

public class PreventDoubleSubmissionMiddleware
{
	private readonly RequestDelegate _next;
	private static readonly ConcurrentDictionary<string, bool> _requestCache = new();

	public PreventDoubleSubmissionMiddleware(RequestDelegate next)
	{
		_next = next;
	}

	public async Task InvokeAsync(HttpContext context)
	{
		var requestId = context.Request.Headers["X-Request-ID"].FirstOrDefault();
		if (requestId != null && !_requestCache.TryAdd(requestId, true))
		{
			context.Response.StatusCode = StatusCodes.Status409Conflict;
			await context.Response.WriteAsync("Duplicate request.");
			return;
		}

		await _next(context);

		if (requestId != null)
		{
			_ = _requestCache.TryRemove(requestId, out _);
		}
	}
}

public static class PreventDoubleSubmissionMiddlewareExtensions
{
	public static IApplicationBuilder UsePreventDoubleSubmission(this IApplicationBuilder builder)
	{
		return builder.UseMiddleware<PreventDoubleSubmissionMiddleware>();
	}
}
