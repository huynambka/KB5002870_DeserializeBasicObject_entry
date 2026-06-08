using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint.Workflow;

[NoNameChangeOnRemoteAuthoring]
public enum SPWorkflowUserContext
{
	Default,
	Initiator,
	Owner,
	Max
}
