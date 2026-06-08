using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Workflow.Activities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[CorrelationParameter("workflowId")]
[ExternalDataExchange]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISharePointService
{
	[CorrelationAlias("workflowId", "e.workflowId")]
	[CorrelationInitializer]
	event EventHandler<SPActivationEventArgs> OnWorkflowActivated;

	[CorrelationAlias("workflowId", "e.workflowId")]
	event EventHandler<SPItemEventArgs> OnWorkflowItemChanged;

	[CorrelationAlias("workflowId", "e.workflowId")]
	event EventHandler<SPItemEventArgs> OnWorkflowItemDeleted;

	void LogToHistoryList(Guid workflowId, SPWorkflowHistoryEventType eventId, int userId, TimeSpan duration, string outcome, string description, string otherData);

	void SetState(Guid workflowId, int index, int state);

	void SendEmail(Guid workflowId, bool includeStatus, StringDictionary headers, string body);

	void UpdateAllTasks(Guid workflowId, SPWorkflowTaskProperties properties);

	[CorrelationInitializer]
	void InitializeWorkflow(Guid workflowId);
}
