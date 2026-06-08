namespace Microsoft.Office.Server.WebControls.UserProfileHelper;

internal class AdminUIGlobal
{
	public enum ScheduleTaskStatus
	{
		Disabled = 3,
		NotScheduled = 2,
		Ready = 0,
		Running = 1,
		Unknown = 4
	}

	public const string FullImportTaskName = "UserImport_Full";

	public const string IncrementalImportTaskName = "UserImport_Incremental";

	public const string QueryString_ErrText = "ErrText";

	public const string QueryString_ErrTitle = "ErrTitle";

	public const string QueryString_MgrPropertyMoveFocus = "MoveFocus";

	public const string SRCH_PRJ_PROFILE_IMPORT = "ProfileImport";

	public const string strActiveDSName = "redmond-ad";

	public const string strEditConnectionFiltersPage = "EditConnectionFilters.aspx";

	public const string strEditDSServerPage = "EditDSServer.aspx";

	public const string strEditLinkPage = "EditLink.aspx";

	public const string strEditPropertyPage = "EditProperty.aspx";

	public const string strEditSectionPage = "EditSection.aspx";

	public const string strErrorIconFileName = "ERROR.gif";

	public const string strFederationExpPage = "SiteOperationRefuse.aspx";

	public const string strFullScript = "csfullcrawl.vbs";

	public const string strIncrementaScript = "csinccrawl.vbs";

	public const string strMainPage = "ProfMngr.aspx";

	public const string strManageLinksPage = "ManageLinks.aspx";

	public const string strManageSubtypesPage = "ManageSubtypes.aspx";

	public const string strManageUserProfileApplicationPage = "ManageUserProfileServiceApplication.aspx?";

	public const string strMgrDSServerPage = "MgrDSServer.aspx";

	public const string strMgrPropertyPage = "MgrProperty.aspx";

	public const string strSchedulePage = "Schedule.aspx";

	public const string strSelectUserPage = "SetDSMain.aspx";

	public const string strSetAccountPage = "SetImportAccount.aspx";

	public const string strSetImportPage = "SetImport.aspx";

	public const string strSiteAdminMain = "Default.aspx";

	public const string strSrchAdminLogViewer = "logviewer.aspx";

	public const string strStatusPage = "ImportStatus.aspx";

	public const string strTitleIconFileName = "Settings.gif";

	public static bool IsIncremental(int nType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool IsDateTimeValid(object dt)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string ToStringWithNumberFormat(object a, Microsoft.Office.Server.SiteContext si, int nNumberDecimalDigits)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string GetFullyQualifiedTaskname(string TaskName, string SiteID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsAudienceOrProfileSchedule(string taskName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static ScheduleTaskStatus GetScheduldTaskStatusFromInt(int nStatus)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string GetString(string aString, bool fHttpEncode)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string GetString(string aString)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
