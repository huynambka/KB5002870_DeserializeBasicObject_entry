using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "1696294e-6039-4c76-8dda-ff85d69f971c")]
public enum EngagementStatus
{
	Approved,
	Proposed,
	Draft,
	Rejected,
	Reproposed
}
