using Microsoft.Office.Project.Server.Utility.JsGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class TeamTasksQueryInfoMissingFields : FilterDalQueryInfoMissingFields
{
	public TeamTasksQueryInfoMissingFields()
	{
		for (int i = 0; i < 11; i++)
		{
			Add("AB_BASE_WORK_" + i);
			Add("AB_BASE_COST_" + i);
			Add("AB_BASE_FINISH_" + i);
			Add("AB_BASE_START_" + i);
			Add("AB_BASE_BUDGET_WORK_" + i);
			Add("AB_BASE_BUDGET_COST_" + i);
		}
		for (int j = 0; j < 11; j++)
		{
			Add("TB_BASE_WORK_" + j);
			Add("TB_BASE_COST_" + j);
			Add("TB_BASE_FINISH_" + j);
			Add("TB_BASE_START_" + j);
			Add("TB_BASE_BUDGET_WORK_" + j);
			Add("TB_BASE_BUDGET_COST_" + j);
			Add("TB_BASE_DUR_" + j);
			Add("TB_BASE_EST_DUR_" + j);
			Add("TB_BASE_EST_FINISH_" + j);
			Add("TB_BASE_EST_START_" + j);
		}
		Add("TASK_PCT_COMP");
		Add("TASK_ACT_DUR");
		Add("TASK_REM_DUR");
		Add("TASK_PHY_PCT_COMP");
		Add("TASK_PARENT_UID");
		Add("TASK_UID");
		Add("MATERIAL_LABEL");
		Add("PROJ_OPT_MINUTES_PER_DAY");
		Add("ASSN_OWNER_NAME");
		Add("ASSN_TEAM_STATUS_PENDING");
		Add("ASSN_IS_CONFIRMED");
		Add("ASSN_TEAM_STATUS_PENDING_SAVED");
		Add("TASK_ID");
		Add("RES_WORK_VAR");
		Add("ASSN_WORK_VAR");
		Add("TASK_WORK_VAR");
		Add("TASK_WBS");
		Add("TASK_VAC");
		Add("ASSN_VAC");
		Add("RES_VAC");
		Add("TASK_WINPROJ_UNIQUE_ID");
		Add("TASK_TOTAL_SLACK");
		Add("TASK_TCPI");
		Add("TaskSVP");
		Add("TASK_SV");
		Add("RES_SV");
		Add("ASSN_SV");
		Add("TASK_START_VAR");
		Add("TASK_START_SLACK");
		Add("TASK_SPI");
		Add("TASK_REM_COST");
		Add("RES_REM_COST");
		Add("ASSN_REM_COST");
		Add("TASK_IS_RECURRING");
		Add("AssignmentProcessStatus");
		Add("TASK_PRIORITY");
		Add("RES_IS_OVERALLOCATED");
		Add("TASK_IS_OVERALLOCATED");
		Add("ASSN_IS_OVERALLOCATED");
		Add("TASK_OUTLINE_NUM");
		Add("TASK_IS_MILESTONE");
		Add("TASK_IS_MARKED");
		Add("TASK_IS_CRITICAL");
		Add("TASK_LATE_START");
		Add("TASK_LATE_FINISH");
		Add("RES_ID");
		Add("AssignmentHyperlinkHref");
		Add("TASK_HYPERLINK_ADDRESS");
		Add("ASSN_HYPERLINK_ADDRESS");
		Add("RES_HYPERLINK_ADDRESS");
		Add("RES_HYPERLINK_FRIENDLY_NAME");
		Add("TASK_HYPERLINK_FRIENDLY_NAME");
		Add("ASSN_HYPERLINK_FRIENDLY_NAME");
		Add("TASK_FREE_SLACK");
		Add("TASK_FIXED_COST_ACCRUAL");
		Add("TASK_FIXED_COST");
		Add("TASK_FINISH_VAR");
		Add("TASK_EVMETHOD");
		Add("TASK_EARLY_START");
		Add("TASK_EARLY_FINISH");
		Add("TASK_EAC");
		Add("TASK_DUR_VAR");
		Add("TASK_SCHED_DUR");
		Add("RES_DEF_ASSN_OWNER_NAME");
		Add("TASK_DEADLINE");
		Add("TaskCVP");
		Add("RES_CV");
		Add("ASSN_CV");
		Add("TASK_CV");
		Add("TASK_CPI");
		Add("TASK_COST_VAR");
		Add("ASSN_COST_VAR");
		Add("RES_COST_VAR");
		Add("TASK_CONTACT");
		Add("TASK_CONSTRAINT_TYPE");
		Add("TASK_CONSTRAINT_DATE");
		Add("RES_BOOKING_TYPE");
		Add("TASK_BCWS");
		Add("ASSN_BCWS");
		Add("RES_BCWS");
		Add("TASK_BCWP");
		Add("ASSN_BCWP");
		Add("RES_BCWP");
		Add("TASK_ACWP");
		Add("ASSN_ACWP");
		Add("RES_ACWP");
		Add("ASSN_STATUS_MANAGER_NAME");
		Add("TASK_DUR");
		Add("TB_BASE_COMMITMENT_FINISH_0");
		Add("TB_BASE_COMMITMENT_START_0");
		Add("TASK_DUR_TXT");
		Add("TASK_START_TXT");
		Add("TASK_FINISH_TXT");
	}
}
