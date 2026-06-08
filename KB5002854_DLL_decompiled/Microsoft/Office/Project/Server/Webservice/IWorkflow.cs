using System;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("Workflow")]
public interface IWorkflow
{
	[PSIWebMethod("ReadWorkflowPhaseList", "ManageWorkflow", IsReadOnlySafeMethod = true)]
	WorkflowDataSet ReadWorkflowPhaseList();

	[PSIWebMethod("ReadWorkflowPhase", "ManageWorkflow", IsReadOnlySafeMethod = true)]
	WorkflowDataSet ReadWorkflowPhase(Guid workflowPhaseUid);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("CreateWorkflowPhase", "ManageWorkflow")]
	void CreateWorkflowPhase(WorkflowDataSet workflowDS);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("WorkflowUpdateWorkflowPhase", "ManageWorkflow")]
	WorkflowDataSet UpdateWorkflowPhase(WorkflowDataSet workflowDS);

	[PSIWebMethod("WorkflowDeleteWorkflowPhases", "ManageWorkflow")]
	void DeleteWorkflowPhases(Guid[] workflowPhaseUid);

	[PSIWebMethod("ReadWorkflowStageList", "ManageWorkflow", IsReadOnlySafeMethod = true)]
	WorkflowDataSet ReadWorkflowStageList();

	[PSIWebMethod("ReadWorkflowStage", "ManageWorkflow", IsReadOnlySafeMethod = true)]
	WorkflowDataSet ReadWorkflowStage(Guid workflowStageUid);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("CreateWorkflowStage", "ManageWorkflow")]
	void CreateWorkflowStage(WorkflowDataSet workflowDS);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("UpdateWorkflowStage", "ManageWorkflow")]
	WorkflowDataSet UpdateWorkflowStage(WorkflowDataSet workflowDS);

	[PSIWebMethod("DeleteWorkflowStages", "ManageWorkflow")]
	void DeleteWorkflowStages(Guid[] workflowStageUid);

	[PSIWebMethod("RunProjectWorkflow", "CustomPermissions")]
	void RunProjectWorkflow(Guid projectUid);

	[PSIWebMethod("ReadWorkflows", "LogOn", IsReadOnlySafeMethod = true)]
	WorkflowDataSet ReadWorkflows();

	[PSIWebMethod("ReadWorkflowStatus", "CustomPermissions", IsReadOnlySafeMethod = true)]
	WorkflowDataSet ReadWorkflowStatus(Guid projUid, bool readAllStagesAndPhases);

	[PSIWebMethod("ReadWorkflowProxyUser", IsReadOnlySafeMethod = true)]
	[RequiresFarmAdmin]
	ResourceDataSet ReadWorkflowProxyUser();

	[PSIWebMethod("UpdateWorkflowProxyUser")]
	[RequiresFarmAdmin]
	void UpdateWorkflowProxyUser(Guid resUid);

	[PSIWebMethod("ReadEnterpriseProjectTypeList", true, new string[] { "ManageWorkflow", "ChangeWorkflow" }, IsReadOnlySafeMethod = true)]
	WorkflowDataSet ReadEnterpriseProjectTypeList();

	[PSIWebMethod("ReadEnterpriseProjectTypeListByDepartment", true, new string[] { "ManageWorkflow", "ChangeWorkflow" }, IsReadOnlySafeMethod = true)]
	WorkflowDataSet ReadEnterpriseProjectTypeListByDepartment(Guid? departmentUid);

	[PSIWebMethod("ReadEnterpriseProjectType", true, new string[] { "ManageWorkflow", "NewProject" }, IsReadOnlySafeMethod = true)]
	WorkflowDataSet ReadEnterpriseProjectType(Guid enterpriseProjectTypeUid);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("CreateEnterpriseProjectType", "ManageWorkflow")]
	void CreateEnterpriseProjectType(WorkflowDataSet workflowDS);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("UpdateEnterpriseProjectType", "ManageWorkflow")]
	WorkflowDataSet UpdateEnterpriseProjectType(WorkflowDataSet workflowDS);

	[PSIWebMethod("DeleteEnterpriseProjectType", "ManageWorkflow")]
	void DeleteEnterpriseProjectTypes(Guid[] enterpriseProjectTypeUid);

	[PSIWebMethod("SetWorkflowStageStatusInformation", "CustomPermissions")]
	void SetWorkflowStageStatusInformation(Guid projUid, Guid workflowStageUid, string statusInformation, int stageStatusValue, bool append);

	[PSIWebMethod("UpdateProjectWorkflow", false, new string[] { "CustomPermissions" })]
	void UpdateProjectWorkflow(Guid projectUid, Guid enterpriseProjectTypeUid);

	[PSIWebMethod("ReadStrategicImpactBehaviorForCurrentWorkflowStage", "CustomPermissions", IsReadOnlySafeMethod = true)]
	int ReadStrategicImpactBehaviorForCurrentWorkflowStage(Guid projectUid);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("QueueUpdateProjectWorkflow", "CustomPermissions")]
	void QueueUpdateProjectWorkflows(WorkflowDataSet dsWorkflow);

	[PSIWebMethod("ReadAvailableEnterpriseProjectTypes", true, new string[] { "ManageWorkflow", "ChangeWorkflow", "NewProject" }, IsReadOnlySafeMethod = true)]
	WorkflowDataSet ReadAvailableEnterpriseProjectTypes();
}
