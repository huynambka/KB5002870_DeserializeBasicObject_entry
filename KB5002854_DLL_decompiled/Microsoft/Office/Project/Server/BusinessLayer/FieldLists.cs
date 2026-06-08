namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class FieldLists
{
	public static FieldList SummaryTaskReadOnly = new FieldList(new string[23]
	{
		"TASK_IS_MILESTONE", "TASK_IGNORES_RES_CAL", "TASK_IS_EFFORT_DRIVEN", "TASK_LEVELING_DELAY", "TASK_LEVELING_CAN_SPLIT", "TASK_LEVELING_ADJUSTS_ASSN", "TASK_DUR_IS_EST", "TASK_SCHED_DUR", "TASK_SCHED_DUR_FMT", "TASK_ACT_DUR",
		"TASK_REM_DUR", "TASK_ACT_START", "TASK_ACT_FINISH", "TASK_PCT_COMP", "TASK_PCT_WORK_COMP", "TASK_TYPE", "TASK_WORK", "TASK_ACT_WORK", "TASK_REM_WORK", "TASK_ACT_COST",
		"TASK_PHY_PCT_COMP", "TASK_EVMETHOD", "TASK_CAL_UID"
	});

	public static FieldList BudgetAssignmentApplicable = new FieldList(new string[14]
	{
		"PROJ_UID", "ASSN_UID", "RES_UID", "TASK_UID", "ASSN_BUDGET_WORK", "ASSN_BUDGET_COST", "ASSN_UNITS", "ASSN_RESUME_DATE", "ASSN_STOP_DATE", "TASK_NAME",
		"ASSN_DELAY_FMT", "ASSN_IS_PUBLISHED", "MOD_DATE", "CREATED_DATE"
	});

	public static FieldList BudgetResourceApplicable = new FieldList(new string[14]
	{
		"PROJ_UID", "RES_UID", "RES_AD_GUID", "RES_NAME", "RES_INITIALS", "RES_PHONETICS", "RES_CODE", "RES_GROUP", "RES_HYPERLINK_ADDRESS", "RES_HYPERLINK_FRIENDLY_NAME",
		"RES_HYPERLINK_SUB_ADDRESS", "RES_TYPE", "RES_BOOKING_TYPE", "RES_MATERIAL_LABEL"
	});
}
