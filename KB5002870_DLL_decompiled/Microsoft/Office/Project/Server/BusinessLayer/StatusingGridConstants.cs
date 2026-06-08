namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class StatusingGridConstants
{
	public const string DelegationDate = "WDELEG_DATE";

	public const string DelegationTime = "WDELEG_TIME";

	public const string DelegatorName = "TDelegatorName";

	public const string DelegateeName = "TDelegeeName";

	public const string Delegated = "TDelegIndicator";

	public const string ManagerName = "TManagerName";

	public const string NewTask = "WASSN_IS_NEW_ASSN";

	public const string PercentWorkComplete = "WASSN_PCT_COMP";

	public const string Selected = "SELECTED";

	public const string TaskMilestone = "TASK_IS_MILESTONE";

	public const string TaskName = "TASK_NAME";

	public const string TaskRowColor = "TSpRowColor";

	public const string TaskPhysicalPercentComplete = "TASK_PHY_PCT_COMP";

	public const string TaskCritical = "TaskCritical";

	public const string PreviewLinkTableName = "Dependency";

	public const string PreviewTaskTableName = "MSP_TASKS";

	public const string TaskNameShowHL = "TASK_NAMEShowHL";

	public const string AssnUpdateStatus = "WASSN_UPDATE_STATUS";

	public const string CustomFieldUpdateStatus = "WWORKGRP_UPDATE_STATUS";

	public const int ErrorRowColor = 1;

	public const int EditRowColor = 2;

	public const int CalcRowColor = 3;

	public const int MaterialFormat = 13;

	public const int InvalidFormat = 14;

	private StatusingGridConstants()
	{
	}

	public static bool IsGridHighlightColumn(string columnName)
	{
		if (!(columnName == "TSpRowColor"))
		{
			return columnName == "TASK_NAMEShowHL";
		}
		return true;
	}
}
