using Microsoft.AspNetCore.Http;
using System.Collections.Concurrent;
using System.Text;

namespace pfr.poc.webapi.Middleware;

public class RateLimitingMiddleware
{
	private readonly RequestDelegate _next;
	private static readonly ConcurrentDictionary<string, int> _requestCounts = new();
	private static readonly TimeSpan _resetPeriod = TimeSpan.FromMinutes(1);
	private readonly int _requestLimit;
	private readonly Timer _resetTimer;

	public RateLimitingMiddleware(RequestDelegate next, int requestLimit = 100)
	{
		_next = next;
		_requestLimit = requestLimit;
		_resetTimer = new Timer(_ => _requestCounts.Clear(), null, _resetPeriod, _resetPeriod);
	}

	public async Task InvokeAsync(HttpContext context)
	{
		var clientIp = context.Connection.RemoteIpAddress?.ToString();
		if (clientIp == null)
		{
			await _next(context);
			return;
		}

		lock (_requestCounts)
		{
			_ = _requestCounts.AddOrUpdate(clientIp, 1, (key, count) =>
			{
				return count >= _requestLimit ? count : count + 1;
			});
		}

		if (_requestCounts.TryGetValue(clientIp, out var requestCount) && requestCount > _requestLimit)
		{
			context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
			context.Response.Headers.Append("Retry-After", _resetPeriod.TotalSeconds.ToString());
			await context.Response.WriteAsync("Rate limit exceeded. Try again later.", Encoding.UTF8);
			return;
		}

		await _next(context);
	}

	~RateLimitingMiddleware()
	{
		_resetTimer?.Dispose();
	}
}
