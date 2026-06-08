using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Wcf.Implementation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.WebServiceProxy;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class Workflow : WcfWorkflowProxyBase<IWorkflow>
{
	private IPlatformContext _context;

	private IWorkflow Impl => new WorkflowImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public WorkflowDataSet ReadWorkflowPhaseList()
	{
		return Impl.ReadWorkflowPhaseList();
	}

	public WorkflowDataSet ReadWorkflowPhase(Guid workflowPhaseUid)
	{
		return Impl.ReadWorkflowPhase(workflowPhaseUid);
	}

	public void CreateWorkflowPhase(WorkflowDataSet workflowDS)
	{
		Impl.CreateWorkflowPhase(workflowDS);
	}

	public WorkflowDataSet UpdateWorkflowPhase(WorkflowDataSet workflowDS)
	{
		return Impl.UpdateWorkflowPhase(workflowDS);
	}

	public void DeleteWorkflowPhases(Guid[] workflowPhaseUid)
	{
		Impl.DeleteWorkflowPhases(workflowPhaseUid);
	}

	public WorkflowDataSet ReadWorkflowStageList()
	{
		return Impl.ReadWorkflowStageList();
	}

	public WorkflowDataSet ReadWorkflowStage(Guid workflowStageUid)
	{
		return Impl.ReadWorkflowStage(workflowStageUid);
	}

	public void CreateWorkflowStage(WorkflowDataSet workflowDS)
	{
		Impl.CreateWorkflowStage(workflowDS);
	}

	public WorkflowDataSet UpdateWorkflowStage(WorkflowDataSet workflowDS)
	{
		return Impl.UpdateWorkflowStage(workflowDS);
	}

	public void DeleteWorkflowStages(Guid[] workflowStageUid)
	{
		Impl.DeleteWorkflowStages(workflowStageUid);
	}

	public void RunProjectWorkflow(Guid projectUid)
	{
		Impl.RunProjectWorkflow(projectUid);
	}

	public WorkflowDataSet ReadWorkflows()
	{
		return Impl.ReadWorkflows();
	}

	public WorkflowDataSet ReadWorkflowStatus(Guid projUid, bool readAllStagesAndPhases)
	{
		return Impl.ReadWorkflowStatus(projUid, readAllStagesAndPhases);
	}

	public ResourceDataSet ReadWorkflowProxyUser()
	{
		return Impl.ReadWorkflowProxyUser();
	}

	public void UpdateWorkflowProxyUser(Guid resUid)
	{
		Impl.UpdateWorkflowProxyUser(resUid);
	}

	public WorkflowDataSet ReadEnterpriseProjectTypeList()
	{
		return Impl.ReadEnterpriseProjectTypeList();
	}

	public WorkflowDataSet ReadEnterpriseProjectTypeListByDepartment(Guid? departmentUid)
	{
		return Impl.ReadEnterpriseProjectTypeListByDepartment(departmentUid);
	}

	public WorkflowDataSet ReadEnterpriseProjectType(Guid enterpriseProjectTypeUid)
	{
		return Impl.ReadEnterpriseProjectType(enterpriseProjectTypeUid);
	}

	public void CreateEnterpriseProjectType(WorkflowDataSet workflowDS)
	{
		Impl.CreateEnterpriseProjectType(workflowDS);
	}

	public WorkflowDataSet UpdateEnterpriseProjectType(WorkflowDataSet workflowDS)
	{
		return Impl.UpdateEnterpriseProjectType(workflowDS);
	}

	public void DeleteEnterpriseProjectTypes(Guid[] enterpriseProjectTypeUid)
	{
		Impl.DeleteEnterpriseProjectTypes(enterpriseProjectTypeUid);
	}

	public void SetWorkflowStageStatusInformation(Guid projUid, Guid workflowStageUid, string statusInformation, int stageStatusValue, bool append)
	{
		Impl.SetWorkflowStageStatusInformation(projUid, workflowStageUid, statusInformation, stageStatusValue, append);
	}

	public void UpdateProjectWorkflow(Guid projectUid, Guid enterpriseProjectTypeUid)
	{
		Impl.UpdateProjectWorkflow(projectUid, enterpriseProjectTypeUid);
	}

	public int ReadStrategicImpactBehaviorForCurrentWorkflowStage(Guid projectUid)
	{
		return Impl.ReadStrategicImpactBehaviorForCurrentWorkflowStage(projectUid);
	}

	public void QueueUpdateProjectWorkflows(WorkflowDataSet dsWorkflow)
	{
		Impl.QueueUpdateProjectWorkflows(dsWorkflow);
	}

	public WorkflowDataSet ReadAvailableEnterpriseProjectTypes()
	{
		return Impl.ReadAvailableEnterpriseProjectTypes();
	}

	internal Workflow(IPlatformContext context)
	{
		_context = context;
	}
}
