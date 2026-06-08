namespace Microsoft.Office.Project.Server.BusinessLayer;

internal enum StatusApprovalErrorStatus
{
	Applied = 0,
	Undefined = 1,
	Conflict = 2,
	ProjectDeleted = 3,
	InvalidUpdate = 4,
	InternalError = 5,
	InvalidDelegation = 4,
	IgnorableErrorStart = 10,
	SchedulingError = 11,
	Count = 12
}
