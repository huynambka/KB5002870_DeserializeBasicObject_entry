using System;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class CurrentWorkflowStage
{
	public readonly Guid StageUid;

	public readonly string StageName;

	public readonly Guid StatusPdpUid;

	public bool IsEmpty => Guid.Empty == StageUid;

	public bool HasStatusPdpUid => Guid.Empty != StatusPdpUid;

	public static CurrentWorkflowStage GetInstance(WorkflowDal dal, Guid projectUid)
	{
		Guid currentStageUid = Guid.Empty;
		string currentStageName = string.Empty;
		Guid currentStatusPdpUid = Guid.Empty;
		dal.ReadCurrentWorkflowStageForProjectNoResult(projectUid, ref currentStageUid, ref currentStageName, ref currentStatusPdpUid);
		return new CurrentWorkflowStage(currentStageUid, currentStageName, currentStatusPdpUid);
	}

	public static CurrentWorkflowStage GetInstance(WorkflowDal dal, Guid projectUid, ISqlBatchRequest batchRequest)
	{
		WorkflowDalBase.ReadCurrentWorkflowStageForProject_BatchResult readCurrentWorkflowStageForProject_BatchResult = dal.ReadCurrentWorkflowStageForProject(batchRequest, projectUid);
		batchRequest.ProcessRequests();
		return new CurrentWorkflowStage(readCurrentWorkflowStageForProject_BatchResult.CurrentStageUid, readCurrentWorkflowStageForProject_BatchResult.CurrentStageName, readCurrentWorkflowStageForProject_BatchResult.CurrentStatusPdp);
	}

	protected CurrentWorkflowStage(Guid currentStageUid, string currentStageName, Guid currentStatusPdpUid)
	{
		StageUid = currentStageUid;
		StageName = currentStageName;
		StatusPdpUid = currentStatusPdpUid;
	}
}
