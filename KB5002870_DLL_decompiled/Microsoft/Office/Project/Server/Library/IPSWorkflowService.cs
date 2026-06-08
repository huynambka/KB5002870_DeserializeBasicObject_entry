using System;
using System.Data;
using System.Workflow.Activities;

namespace Microsoft.Office.Project.Server.Library;

[CLSCompliant(false)]
[ExternalDataExchange]
public interface IPSWorkflowService
{
	void CleanupAfterWF(ProjectWorkflowContext workflowContext, bool error);

	void RegisterForEvent(ProjectWorkflowContext workflowContext, Guid instanceUid, string eventName, Guid correlationId, Guid subscriptionUid);

	void UnregisterForEvent(ProjectWorkflowContext workflowContext, Guid subscriptionUid);

	int GetEventSubscriptionCount(ProjectWorkflowContext workflowContext, Guid instanceUid, string eventName, Guid correlationId);

	void SetInitialStages(ProjectWorkflowContext workflowContext, DataSet stageInfo);

	void SetProjectProperty(ProjectWorkflowContext workflowContext, string propertyName, Guid mdPropUid, string textPropertyValue, decimal numericPropertyValue, DateTime dateTimePropertyValue, string durationPropertyValue, bool flagPropertyValue, Guid codePropertyValue, bool deleteValue, Guid jobUid);

	void SetProjectStage(ProjectWorkflowContext workflowContext, Guid stageUid, bool leavingStage);

	bool CheckRequiredFields(ProjectWorkflowContext workflowContext, Guid stageUid, bool alwaysWait);

	QueueConstants.JobState CheckQueueProcessed(ProjectWorkflowContext workflowContext, Guid jobUid);

	CompareProjectPropertyResult CompareProjectProperty(ProjectWorkflowContext workflowContext, string propertyName, Guid mdPropUid, ProjectPropertyCompareOperator compareOperator, string textPropertyValue, decimal numericPropertyValue, DateTime dateTimePropertyValue, string durationPropertyValue, bool flagPropertyValue, Guid codePropertyValue);

	void UpdateStageStatusInformation(ProjectWorkflowContext workflowContext, Guid stageUid, string statusInformation, UpdateProjectStageStatusFieldValue stageStatusValue, bool append);

	void UpdateCurrentStageStatusInformation(ProjectWorkflowContext workflowContext, string statusInformation, UpdateProjectStageStatusFieldValue stageStatusValue, bool append);

	string[] ReadProjectProperty(ProjectWorkflowContext workflowContext, string propertyName, Guid mdPropUid);

	string[] ReadProjectSecurityGroupMembers(ProjectWorkflowContext workflowContext, Guid securityGroupUid, bool filterByDepartment);
}
