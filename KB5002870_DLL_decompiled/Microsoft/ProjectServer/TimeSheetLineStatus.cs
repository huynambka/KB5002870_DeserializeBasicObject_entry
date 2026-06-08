using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "8851DF16-9294-46E0-94B8-C2D6E8D59DF5")]
public enum TimeSheetLineStatus
{
	NotSpecified,
	Pending,
	Approved,
	Rejected,
	NotApplicable,
	PendingApproval
}
