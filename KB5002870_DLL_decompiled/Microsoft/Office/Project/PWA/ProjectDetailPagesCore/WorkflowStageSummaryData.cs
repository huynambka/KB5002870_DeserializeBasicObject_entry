using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class WorkflowStageSummaryData
{
	public readonly string PhaseName;

	public readonly string StageName;

	public readonly string StageInfo;

	public readonly string StageState;

	public static WorkflowStageSummaryData GetInstance(WorkflowDataSet.WorkflowStatusRow workflowStage, PJContext pjContext)
	{
		TextConverter textConverter = new TextConverter(pjContext);
		if (workflowStage == null)
		{
			return new WorkflowStageSummaryData(string.Empty, string.Empty, string.Empty, string.Empty);
		}
		string status = ((!Enum.IsDefined(typeof(Workflow.StageStatus), workflowStage.STAGE_STATUS)) ? string.Empty : textConverter.ToString(ConversionType.WorflowStageStatus, workflowStage.STAGE_STATUS));
		string info = (workflowStage.IsSTAGE_INFONull() ? string.Empty : workflowStage.STAGE_INFO);
		return new WorkflowStageSummaryData(workflowStage.PHASE_NAME, workflowStage.STAGE_NAME, info, status);
	}

	protected WorkflowStageSummaryData(string phase, string stage, string info, string status)
	{
		PhaseName = phase;
		StageName = stage;
		StageInfo = info;
		StageState = status;
	}
}
