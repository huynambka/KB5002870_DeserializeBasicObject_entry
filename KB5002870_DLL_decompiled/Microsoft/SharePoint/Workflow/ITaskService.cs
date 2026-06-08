using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Workflow.Activities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[CorrelationParameter("taskId")]
[ExternalDataExchange]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ITaskService
{
	[CorrelationAlias("taskId", "e.taskId")]
	event EventHandler<SPTaskServiceEventArgs> OnTaskCreated;

	[CorrelationAlias("taskId", "e.taskId")]
	event EventHandler<SPTaskServiceEventArgs> OnTaskDeleted;

	[CorrelationAlias("taskId", "e.taskId")]
	event EventHandler<SPTaskServiceEventArgs> OnTaskChanged;

	[CorrelationInitializer]
	int CreateTask(Guid taskId, SPWorkflowTaskProperties properties, HybridDictionary specialPermissions);

	[CorrelationInitializer]
	int CreateTaskWithContentType(Guid taskId, SPWorkflowTaskProperties properties, string taskContentTypeId, HybridDictionary specialPermissions);

	void UpdateTask(Guid taskId, SPWorkflowTaskProperties properties);

	void DeleteTask(Guid taskId);

	void CompleteTask(Guid taskId, string taskOutcome);

	void RollbackTask(Guid taskId, string reason);
}
