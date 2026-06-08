using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class WorkflowConfiguration
{
	public static void AddOutOfTheBoxWorkflowPhases(WorkflowDataSet workflowData, WorkflowConfigMetaData configMetaData, Workflow workflow, IPlatformContext context)
	{
		bool flag = false;
		foreach (WorkflowPhaseData phase in configMetaData.Phases)
		{
			flag |= AddPhaseIfNeeded(phase, workflowData, context);
		}
		if (flag)
		{
			context.Error.SendTraceTag(1668313650u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "AddOutOfTheBoxWorkflowPhases: Creating workflow phases.");
			workflow.CreateWorkflowPhase(workflowData);
			workflowData.AcceptChanges();
		}
	}

	private static bool AddPhaseIfNeeded(WorkflowPhaseData phase, WorkflowDataSet workflowData, IPlatformContext context)
	{
		if (workflowData.WorkflowPhase.FindByPHASE_UID(phase.PhaseUid) != null)
		{
			return false;
		}
		context.Error.SendTraceTag(1668313652u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "AddPhase: Configuring OOB workflow phase " + PIIUtility.FormatForPIIScrub(phase.Name) + ".");
		WorkflowDataSet.WorkflowPhaseRow workflowPhaseRow = workflowData.WorkflowPhase.NewWorkflowPhaseRow();
		workflowPhaseRow.PHASE_UID = phase.PhaseUid;
		workflowPhaseRow.PHASE_NAME = phase.Name;
		workflowPhaseRow.PHASE_DESCRIPTION = phase.Description;
		workflowData.WorkflowPhase.AddWorkflowPhaseRow(workflowPhaseRow);
		return true;
	}
}
