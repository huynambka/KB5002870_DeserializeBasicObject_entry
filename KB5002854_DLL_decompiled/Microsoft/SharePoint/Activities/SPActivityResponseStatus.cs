namespace Microsoft.SharePoint.Activities;

public enum SPActivityResponseStatus
{
	Success,
	UnknownError,
	BadRequest,
	AccessDenied,
	ActivityNotFound,
	ActivityAlreadyExists,
	Disabled,
	InternalError
}
