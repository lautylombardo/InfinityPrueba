using Microsoft.AspNetCore.Http;
using System.IO.Compression;

namespace pfr.poc.webapi.Middleware;

public class ResponseCompressionMiddleware
{
	private readonly RequestDelegate _next;

	public ResponseCompressionMiddleware(RequestDelegate next)
	{
		_next = next;
	}

	public async Task InvokeAsync(HttpContext context)
	{
		var originalBodyStream = context.Response.Body;

		await using var compressedBodyStream = new MemoryStream();
		context.Response.Body = compressedBodyStream;

		try
		{
			await _next(context);

			if (context.Response.StatusCode == StatusCodes.Status200OK)
			{
				context.Response.Headers.Append("Content-Encoding", "gzip");

				_ = compressedBodyStream.Seek(0, SeekOrigin.Begin);

				await using var gzipStream = new GZipStream(originalBodyStream, CompressionMode.Compress, true);
				await compressedBodyStream.CopyToAsync(gzipStream);
				await gzipStream.FlushAsync();
			}
		}
		finally
		{
			context.Response.Body = originalBodyStream;
		}
	}
}
