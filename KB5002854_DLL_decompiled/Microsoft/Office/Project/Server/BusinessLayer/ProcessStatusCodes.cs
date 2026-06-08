namespace Microsoft.Office.Project.Server.BusinessLayer;

internal enum ProcessStatusCodes
{
	None,
	SaveNeeded,
	SubmissionNeeded,
	AwaitingApproval,
	Rejected,
	UpdateNeeded,
	Updated,
	Locked,
	Completed
}
