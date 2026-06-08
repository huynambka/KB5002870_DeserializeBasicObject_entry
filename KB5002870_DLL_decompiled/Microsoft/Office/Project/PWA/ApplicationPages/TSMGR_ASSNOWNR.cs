namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class TSMGR_ASSNOWNR
{
	internal enum pageTypes
	{
		TimesheetMgr,
		AssignmentOwner
	}

	internal static string[] _ctrlLabels = new string[2] { "ADMIN_ADDMODIFYUSER_TIMESHEET_MGR_LBL", "ADMIN_ADDMODIFYUSER_ASSN_OWNER_LBL" };

	internal static string[] _ctrlTSIds = new string[3] { "idCF_cbTimeSheetManagerBulkEditCB", "idTimeSheetManager", "idGetTimeSheetManagerBtn" };

	internal static string[] _ctrlASIds = new string[3] { "idCF_cbAssignmentOwnerBulkEditCB", "idAssignmentOwner", "idGetAssignmentOwnerBtn" };

	internal static string[] _ctrlTitles = new string[2] { "ADMIN_ADDMODIFYUSER_TIMESHEET_MGR_ALT", "ADMIN_ADDMODIFYUSER_ASSN_OWNER_ALT" };
}
