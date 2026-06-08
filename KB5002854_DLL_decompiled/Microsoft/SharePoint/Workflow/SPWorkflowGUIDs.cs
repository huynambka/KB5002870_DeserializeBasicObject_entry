using System;

namespace Microsoft.SharePoint.Workflow;

internal class SPWorkflowGUIDs
{
	public static readonly Guid WorkflowTaskType = new Guid(3186286344u, 49765, 4560, 188, 237, 0, 160, 201, 10, 181, 15);

	public static readonly Guid WorkItemHostType = new Guid(3186286345u, 49765, 4560, 188, 237, 0, 160, 201, 10, 181, 15);

	public static readonly Guid WorkflowFailover = new Guid(3186286359u, 49765, 4560, 188, 237, 0, 160, 201, 10, 181, 15);

	public static readonly Guid WorkflowTimerType = new Guid(3186286201u, 49765, 4560, 188, 237, 0, 160, 201, 10, 181, 15);

	public static readonly Guid WorkflowAutoCleanType = new Guid(3186286360u, 49765, 4560, 188, 237, 0, 160, 201, 10, 181, 15);
}
