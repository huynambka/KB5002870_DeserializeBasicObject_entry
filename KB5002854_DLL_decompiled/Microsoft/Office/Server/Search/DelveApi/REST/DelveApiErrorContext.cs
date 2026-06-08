namespace Microsoft.Office.Server.Search.DelveApi.REST;

internal sealed class DelveApiErrorContext
{
	public const DelveApiErrorCode DefaultAuthError = DelveApiErrorCode.SharePointUnauthorizedError;

	public const DelveApiErrorCode DefaultForbiddenError = DelveApiErrorCode.SharePointForbiddenError;

	public const DelveApiErrorCode DefaultInternalServerError = DelveApiErrorCode.InternalApiError;

	public DelveApiErrorCode AuthError { get; set; }

	public DelveApiErrorCode ForbiddenError { get; set; }

	public DelveApiErrorCode InternalServerErrorCode { get; set; }

	public string MethodName { get; set; }

	public DelveApiErrorContext(string methodName, DelveApiErrorCode authError = DelveApiErrorCode.SharePointUnauthorizedError, DelveApiErrorCode forbiddenError = DelveApiErrorCode.SharePointForbiddenError, DelveApiErrorCode internalServerErrorCode = DelveApiErrorCode.InternalApiError)
	{
		AuthError = authError;
		ForbiddenError = forbiddenError;
		InternalServerErrorCode = internalServerErrorCode;
		MethodName = methodName;
	}
}
