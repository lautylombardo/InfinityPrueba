using Microsoft.AspNetCore.Http;

namespace pfr.poc.webapi.Middleware;

public class ResponseCacheMiddleware
{
	private readonly RequestDelegate _next;
	private static readonly string[] VaryHeaderValues = new[] { "Accept-Encoding" };

	public ResponseCacheMiddleware(RequestDelegate next)
	{
		_next = next;
	}

	public async Task InvokeAsync(HttpContext context)
	{
		context.Response.GetTypedHeaders().CacheControl = new Microsoft.Net.Http.Headers.CacheControlHeaderValue()
		{
			Public = true,
			MaxAge = TimeSpan.FromMinutes(5)
		};

		context.Response.Headers.Append("Vary", VaryHeaderValues);

		await _next(context);
	}
}
