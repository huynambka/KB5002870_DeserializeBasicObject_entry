using System;
using System.Data;
using System.Text;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class WorkflowStatus
{
	internal static Guid FindCurrentStageUniqueId(WorkflowDataSet dsWorkflow)
	{
		return FindCurrentStage(dsWorkflow)?.STAGE_UID ?? Guid.Empty;
	}

	internal static Guid FindCurrentStageUniqueId(Guid projectUid, PJContext pjContext)
	{
		WorkflowDataSet workflowDataSet = pjContext.PSI.WorkflowWebService.ReadWorkflowStatus(projectUid, readAllStagesAndPhases: true);
		if (workflowDataSet == null)
		{
			return Guid.Empty;
		}
		return FindCurrentStageUniqueId(workflowDataSet);
	}

	internal static WorkflowDataSet.WorkflowStatusRow FindCurrentStage(WorkflowDataSet dsWorkflow)
	{
		WorkflowDataSet.WorkflowStatusRow workflowStatusRow = FindCurrentStageByStatus(dsWorkflow);
		if (workflowStatusRow == null)
		{
			workflowStatusRow = FindCurrentStageByLastModifiedDate(dsWorkflow);
		}
		return workflowStatusRow;
	}

	private static WorkflowDataSet.WorkflowStatusRow FindCurrentStageByStatus(WorkflowDataSet dsWorkflow)
	{
		int[] values = new int[3] { 1, 2, 3 };
		return FindMostRecentRowWithFilter(dsWorkflow, "STAGE_STATUS in (" + ListForInClause(values) + ")");
	}

	private static string ListForInClause(int[] values)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (int num in values)
		{
			stringBuilder.AppendFormat("{0},", num);
		}
		return stringBuilder.ToString().TrimEnd(',');
	}

	private static WorkflowDataSet.WorkflowStatusRow FindCurrentStageByLastModifiedDate(WorkflowDataSet dsWorkflow)
	{
		return FindMostRecentRowWithFilter(dsWorkflow, string.Empty);
	}

	private static WorkflowDataSet.WorkflowStatusRow FindMostRecentRowWithFilter(WorkflowDataSet dsWorkflow, string filter)
	{
		DataView defaultView = dsWorkflow.WorkflowStatus.DefaultView;
		DataViewFilterSnapshot instance = DataViewFilterSnapshot.GetInstance(defaultView);
		defaultView.RowFilter = filter;
		defaultView.Sort = "MOD_DATE DESC";
		try
		{
			if (defaultView.Count > 0)
			{
				return defaultView[0].Row as WorkflowDataSet.WorkflowStatusRow;
			}
			return null;
		}
		finally
		{
			instance.Restore(defaultView);
		}
	}
}
