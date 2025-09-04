using Microsoft.AspNetCore.Http;

namespace pfr.poc.webapi.Middleware;

public class ResponseBodyInspectionMiddleware
{
	private readonly RequestDelegate _next;

	public ResponseBodyInspectionMiddleware(RequestDelegate next)
	{
		_next = next;
	}

	public async Task InvokeAsync(HttpContext context)
	{
		var originalBodyStream = context.Response.Body;

		await using var temporaryBodyStream = new MemoryStream();
		context.Response.Body = temporaryBodyStream;

		try
		{
			await _next(context);

			_ = temporaryBodyStream.Seek(0, SeekOrigin.Begin);
			var responseBody = await new StreamReader(temporaryBodyStream).ReadToEndAsync();

			if (responseBody != null)
			{
				responseBody = responseBody.Replace("example", "modified-example");
			}

			_ = context.Response.Headers.Remove("Content-Length");

			temporaryBodyStream.SetLength(0);
			await using var writer = new StreamWriter(temporaryBodyStream);
			await writer.WriteAsync(responseBody);
			await writer.FlushAsync();

			_ = temporaryBodyStream.Seek(0, SeekOrigin.Begin);
			await temporaryBodyStream.CopyToAsync(originalBodyStream);
		}
		finally
		{
			context.Response.Body = originalBodyStream;
		}
	}
}