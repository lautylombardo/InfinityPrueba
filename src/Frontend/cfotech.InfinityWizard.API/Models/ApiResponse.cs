using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace cfotech.InfinityWizard.api.Models;

public class ApiResponse<T>
{
	public T? Data { get; }
	public HttpStatusCode StatusCode { get; }
	public string? Message { get; }
	
	[JsonIgnore]
	public bool IsSuccess => ((int)StatusCode >= 200 && (int)StatusCode < 300);

	private ApiResponse() { }

	private ApiResponse(T data, HttpStatusCode statusCode, string message)
	{
		Data = data;
		StatusCode = statusCode;
		Message = message;
	}

	public static ApiResponse<T> Success(T data, string? message = null, HttpStatusCode statusCode = HttpStatusCode.OK)
		=> new(data, statusCode, message!);

	public static ApiResponse<T> Failure(HttpStatusCode statusCode, string message, T? data = default)
		=> new(data!, statusCode, message);
}

public static class ApiResponseJsonExtensions
{
	private static readonly JsonSerializerOptions _defaultJsonOptions = new()
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
		WriteIndented = false
	};

	public static string ToJson<T>(this ApiResponse<T> ar, JsonSerializerOptions? options = null)
		=> JsonSerializer.Serialize(ar, options ?? _defaultJsonOptions);

	public static ApiResponse<T>? FromJsonToApiResponse<T>(this string json, JsonSerializerOptions? options = null)
		=> JsonSerializer.Deserialize<ApiResponse<T>>(json, options ?? _defaultJsonOptions);
}