using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/", Name = "Workflow")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface IWorkflow
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadWorkflowPhaseList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadWorkflowPhaseListResponse")]
	WorkflowDataSet ReadWorkflowPhaseList();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadWorkflowPhase", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadWorkflowPhaseResponse")]
	WorkflowDataSet ReadWorkflowPhase(Guid workflowPhaseUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/CreateWorkflowPhase", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/CreateWorkflowPhaseResponse")]
	void CreateWorkflowPhase(WorkflowDataSet workflowDS);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/UpdateWorkflowPhase", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/UpdateWorkflowPhaseResponse")]
	WorkflowDataSet UpdateWorkflowPhase(WorkflowDataSet workflowDS);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/DeleteWorkflowPhases", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/DeleteWorkflowPhasesResponse")]
	void DeleteWorkflowPhases(Guid[] workflowPhaseUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadWorkflowStageList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadWorkflowStageListResponse")]
	WorkflowDataSet ReadWorkflowStageList();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadWorkflowStage", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadWorkflowStageResponse")]
	WorkflowDataSet ReadWorkflowStage(Guid workflowStageUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/CreateWorkflowStage", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/CreateWorkflowStageResponse")]
	void CreateWorkflowStage(WorkflowDataSet workflowDS);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/UpdateWorkflowStage", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/UpdateWorkflowStageResponse")]
	WorkflowDataSet UpdateWorkflowStage(WorkflowDataSet workflowDS);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/DeleteWorkflowStages", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/DeleteWorkflowStagesResponse")]
	void DeleteWorkflowStages(Guid[] workflowStageUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/RunProjectWorkflow", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/RunProjectWorkflowResponse")]
	void RunProjectWorkflow(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadWorkflows", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadWorkflowsResponse")]
	WorkflowDataSet ReadWorkflows();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadWorkflowStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadWorkflowStatusResponse")]
	WorkflowDataSet ReadWorkflowStatus(Guid projUid, bool readAllStagesAndPhases);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadWorkflowProxyUser", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadWorkflowProxyUserResponse")]
	ResourceDataSet ReadWorkflowProxyUser();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/UpdateWorkflowProxyUser", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/UpdateWorkflowProxyUserResponse")]
	void UpdateWorkflowProxyUser(Guid resUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadEnterpriseProjectTypeList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadEnterpriseProjectTypeListResponse")]
	WorkflowDataSet ReadEnterpriseProjectTypeList();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadEnterpriseProjectTypeListByDepartment", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadEnterpriseProjectTypeListByDepartmentResponse")]
	WorkflowDataSet ReadEnterpriseProjectTypeListByDepartment(Guid? departmentUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadEnterpriseProjectType", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadEnterpriseProjectTypeResponse")]
	WorkflowDataSet ReadEnterpriseProjectType(Guid enterpriseProjectTypeUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/CreateEnterpriseProjectType", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/CreateEnterpriseProjectTypeResponse")]
	void CreateEnterpriseProjectType(WorkflowDataSet workflowDS);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/UpdateEnterpriseProjectType", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/UpdateEnterpriseProjectTypeResponse")]
	WorkflowDataSet UpdateEnterpriseProjectType(WorkflowDataSet workflowDS);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/DeleteEnterpriseProjectTypes", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/DeleteEnterpriseProjectTypesResponse")]
	void DeleteEnterpriseProjectTypes(Guid[] enterpriseProjectTypeUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/SetWorkflowStageStatusInformation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/SetWorkflowStageStatusInformationResponse")]
	void SetWorkflowStageStatusInformation(Guid projUid, Guid workflowStageUid, string statusInformation, int stageStatusValue, bool append);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/UpdateProjectWorkflow", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/UpdateProjectWorkflowResponse")]
	void UpdateProjectWorkflow(Guid projectUid, Guid enterpriseProjectTypeUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadStrategicImpactBehaviorForCurrentWorkflowStage", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadStrategicImpactBehaviorForCurrentWorkflowStageResponse")]
	int ReadStrategicImpactBehaviorForCurrentWorkflowStage(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/QueueUpdateProjectWorkflows", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/QueueUpdateProjectWorkflowsResponse")]
	void QueueUpdateProjectWorkflows(WorkflowDataSet dsWorkflow);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadAvailableEnterpriseProjectTypes", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/ReadAvailableEnterpriseProjectTypesResponse")]
	WorkflowDataSet ReadAvailableEnterpriseProjectTypes();
}
