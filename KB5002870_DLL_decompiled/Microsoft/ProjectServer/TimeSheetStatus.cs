using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "A414C940-42AC-4ED7-8123-299D2F67B850")]
public enum TimeSheetStatus
{
	NotSpecified,
	InProgress,
	Submitted,
	Acceptable,
	Approved,
	Rejected,
	PendingSubmit
}
