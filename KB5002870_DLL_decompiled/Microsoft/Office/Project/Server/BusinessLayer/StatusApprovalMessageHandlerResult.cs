namespace Microsoft.Office.Project.Server.BusinessLayer;

internal enum StatusApprovalMessageHandlerResult
{
	Success,
	CanceledByEventHandler,
	InternalError,
	SchedulingError,
	PcsLoadFailure
}
