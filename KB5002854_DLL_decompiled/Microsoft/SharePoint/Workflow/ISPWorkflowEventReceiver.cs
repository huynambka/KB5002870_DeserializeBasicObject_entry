using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISPWorkflowEventReceiver
{
	void WorkflowStarting(SPWorkflowEventProperties properties);

	void WorkflowStarted(SPWorkflowEventProperties properties);

	void WorkflowPostponed(SPWorkflowEventProperties properties);

	void WorkflowCompleted(SPWorkflowEventProperties properties);
}
