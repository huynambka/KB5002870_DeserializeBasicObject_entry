namespace Microsoft.SharePoint.EmailIntegration;

public enum RequestStatus
{
	Success,
	PendingApproval,
	ApprovalDenied,
	DuplicateAlias,
	InvalidArgument,
	ServiceNotConfigured,
	AccessDenied,
	ServerUnavailable,
	ObjectNotFound,
	InvalidMember,
	InternalError
}
