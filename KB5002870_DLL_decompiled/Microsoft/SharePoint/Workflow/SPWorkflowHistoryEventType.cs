using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint.Workflow;

[NoNameChangeOnRemoteAuthoring]
public enum SPWorkflowHistoryEventType
{
	None,
	WorkflowStarted,
	WorkflowCompleted,
	WorkflowCancelled,
	WorkflowDeleted,
	TaskCreated,
	TaskCompleted,
	TaskModified,
	TaskRolledBack,
	TaskDeleted,
	WorkflowError,
	WorkflowComment
}
