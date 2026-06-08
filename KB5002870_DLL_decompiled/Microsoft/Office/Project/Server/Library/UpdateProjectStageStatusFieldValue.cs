using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

[ClientCallableType(ServerTypeId = "8198B4E3-1235-4338-9CA2-FCA981A4C55C")]
public enum UpdateProjectStageStatusFieldValue
{
	None,
	WaitingForInput,
	WaitingForApproval,
	WorkflowProcessing
}
