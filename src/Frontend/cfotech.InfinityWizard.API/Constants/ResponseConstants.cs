namespace cfotech.InfinityWizard.api.Constants;

public static class ResponseConstants
{
	public const string Success = "Operation completed successfully.";
	public const string NotFound = "The requested resource was not found.";
	public const string BadRequest = "The request was invalid or cannot be served.";
	public const string Unauthorized = "Authentication is required and has failed or has not yet been provided.";
	public const string Forbidden = "You do not have permission to access this resource.";
	public const string InternalServerError = "An unexpected error occurred on the server.";
	public const string Conflict = "A conflict occurred with the current state of the resource.";
	public const string Created = "The resource was created successfully.";
	public const string Updated = "The resource was updated successfully.";
	public const string Deleted = "The resource was deleted successfully.";
}
