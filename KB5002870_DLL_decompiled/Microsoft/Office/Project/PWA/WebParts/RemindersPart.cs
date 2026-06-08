using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Net;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.Server;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RemindersPart : PWAPart, IWebEditable
{
	private PermissionBitmask _globalPermissions;

	private string _baseViewID = 10.ToString(CultureInfo.InvariantCulture);

	private bool _showProjectsLink = true;

	private bool _showReportsLink = true;

	private bool _showNewTasksAssignedToMe = true;

	private bool _showMyUnsubmittedTimesheets;

	private bool _showLateTimesheetsFromResources;

	private bool _showTasksToApprove = true;

	private bool _showTimesheetsFromResourcesPendingApproval;

	private bool _showAdminTimeOffRequestsToApprove;

	private bool _showProjectTimesheetLinesPendingApproval;

	private bool _showIssuesAssignedToMe;

	private bool _showRisksAssignedToMe;

	private bool _showOverdueStatusReports;

	internal PWATilesViewWebPart _remindersTile = new PWATilesViewWebPart();

	private int[] _reminderCount;

	private int _tilesIndex;

	private string _imageLocation;

	[DefaultValue("10")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string BaseViewID
	{
		get
		{
			return _baseViewID;
		}
		set
		{
			_baseViewID = value;
		}
	}

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public bool ShowProjectLink
	{
		get
		{
			return _showProjectsLink;
		}
		set
		{
			_showProjectsLink = value;
		}
	}

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public bool ShowReportsLink
	{
		get
		{
			return _showReportsLink;
		}
		set
		{
			_showReportsLink = value;
		}
	}

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public bool ShowNewTasksAssignedToMe
	{
		get
		{
			return _showNewTasksAssignedToMe;
		}
		set
		{
			_showNewTasksAssignedToMe = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public bool ShowMyUnsubmittedTimesheets
	{
		get
		{
			return _showMyUnsubmittedTimesheets;
		}
		set
		{
			_showMyUnsubmittedTimesheets = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public bool ShowLateTimesheetsFromResources
	{
		get
		{
			return _showLateTimesheetsFromResources;
		}
		set
		{
			_showLateTimesheetsFromResources = value;
		}
	}

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public bool ShowTaskUpdatesToApprove
	{
		get
		{
			return _showTasksToApprove;
		}
		set
		{
			_showTasksToApprove = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public bool ShowTimesheetsFromResourcesPendingApproval
	{
		get
		{
			return _showTimesheetsFromResourcesPendingApproval;
		}
		set
		{
			_showTimesheetsFromResourcesPendingApproval = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public bool ShowAdminTimeOffRequestsToApprove
	{
		get
		{
			return _showAdminTimeOffRequestsToApprove;
		}
		set
		{
			_showAdminTimeOffRequestsToApprove = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public bool ShowProjectTimesheetLinesPendingApproval
	{
		get
		{
			return _showProjectTimesheetLinesPendingApproval;
		}
		set
		{
			_showProjectTimesheetLinesPendingApproval = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public bool ShowIssuesAssignedToMe
	{
		get
		{
			return _showIssuesAssignedToMe;
		}
		set
		{
			_showIssuesAssignedToMe = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public bool ShowRisksAssignedToMe
	{
		get
		{
			return _showRisksAssignedToMe;
		}
		set
		{
			_showRisksAssignedToMe = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public bool ShowOverdueStatusReports
	{
		get
		{
			return _showOverdueStatusReports;
		}
		set
		{
			_showOverdueStatusReports = value;
		}
	}

	protected override bool MinimizeRibbon => true;

	public override object WebBrowsableObject
	{
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		get
		{
			return this;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_CreateChildControls()
	{
		((Control)(object)this).Controls.Clear();
		try
		{
			SetTilesViewProperties();
			PopulateReminders();
			((Control)(object)this).Controls.Add((Control)(object)_remindersTile);
		}
		catch (WebException)
		{
			if (string.IsNullOrEmpty(PsiUrl))
			{
				((Control)(object)this).Controls.Add(new LiteralControl(PJUtility.GetLocalizedString(string.IsNullOrEmpty(PsiUrl) ? "WEBPARTS_PWAPART_BLANKPSIURL_ERR" : "WEBPARTS_PWAPART_INVALIDPSIURL_ERR", ((Part)(object)this).Title)));
			}
		}
		((Control)(object)this).ChildControlsCreated = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		_globalPermissions = PJContext.Current.Security.GetGlobalPermissions();
		_imageLocation = GetClusterImageLocation();
		((Part)(object)this).ChromeType = PartChromeType.None;
		RibbonScriptManager.ManualInitRibbon(((Control)(object)this).Page, PjContext);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnPreRender(EventArgs e)
	{
		PreFetchCommonJSFiles();
		base.PWA_OnPreRender(e);
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public override EditorPartCollection CreateEditorParts()
	{
		List<EditorPart> list = new List<EditorPart>();
		ITemplate remindersEditorTemplate = GetRemindersEditorTemplate();
		list.Add(new RemindersPartEditor(remindersEditorTemplate));
		return new EditorPartCollection(list);
	}

	private int GetReminderCount(Reminders.Type reminderType)
	{
		if (_reminderCount == null)
		{
			GetAllRemindersCount();
		}
		return _reminderCount[(int)reminderType];
	}

	private void PopulateReminders()
	{
		PopulateProjectsNavigationTile();
		GetApprovalsReminders();
		GetTasksReminders();
		GetTimesheetReminders();
		GetTeamTimesheetReminders();
		GetIssuesAndRisksReminders();
		GetStatusReportsReminders();
		PopulateReportsNavigationTile();
	}

	private void PopulateProjectsNavigationTile()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		if (ShowProjectLink)
		{
			PWATilesViewWebPart remindersTile = _remindersTile;
			TileData val = new TileData();
			val.ID = _tilesIndex;
			val.TileOrder = _tilesIndex++;
			val.Title = PJUtility.GetLocalizedString("REMIND_PROJECTS_TILE_HEADING");
			val.BackgroundImageLocation = _imageLocation;
			val.Description = string.Empty;
			val.LaunchBehavior = (TileLaunchBehavior)0;
			val.LinkLocation = PjContext.GetWebPartPageUrl("Projects.aspx");
			val.BackgroundImageClusterLeft = ClusteredImageDimensions.Reminders.X[0];
			val.BackgroundImageClusterTop = ClusteredImageDimensions.Reminders.Y[0];
			remindersTile.AddTile(val);
		}
	}

	private void PopulateReportsNavigationTile()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		if (ShowReportsLink && _globalPermissions[PSSecurityGlobalPermission.ViewBusinessIntelligenceLink])
		{
			PWATilesViewWebPart remindersTile = _remindersTile;
			TileData val = new TileData();
			val.ID = _tilesIndex;
			val.TileOrder = _tilesIndex++;
			val.Title = PJUtility.GetLocalizedString("REMIND_REPORTS_TILE_HEADING");
			val.BackgroundImageLocation = _imageLocation;
			val.Description = string.Empty;
			val.LaunchBehavior = (TileLaunchBehavior)0;
			val.LinkLocation = SPUrlUtility.CombineUrl(PjContext.PWALayoutPath, "/ReportCenter/ReportCenterHome.aspx");
			val.BackgroundImageClusterLeft = ClusteredImageDimensions.Reminders.X[1];
			val.BackgroundImageClusterTop = ClusteredImageDimensions.Reminders.Y[1];
			remindersTile.AddTile(val);
		}
	}

	private void GetAllRemindersCount()
	{
		_reminderCount = PjContext.PSI.PWAWebService.AdminGetAllRemindersCount(ShowNewTasksAssignedToMe, ShowLateTimesheetsFromResources, ShowMyUnsubmittedTimesheets, ShowTaskUpdatesToApprove, ShowTimesheetsFromResourcesPendingApproval, ShowAdminTimeOffRequestsToApprove, ShowOverdueStatusReports, ShowIssuesAssignedToMe, ShowRisksAssignedToMe, ShowProjectTimesheetLinesPendingApproval);
	}

	private void GetApprovalsReminders()
	{
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected O, but got Unknown
		if (!ShowTaskUpdatesToApprove && !ShowAdminTimeOffRequestsToApprove && !ShowTimesheetsFromResourcesPendingApproval && !ShowProjectTimesheetLinesPendingApproval)
		{
			return;
		}
		bool flag = false;
		int num = 0;
		if (ShowTaskUpdatesToApprove)
		{
			int reminderCount = GetReminderCount(Reminders.Type.AdminTasksUpdatesToApproveReminder);
			if (reminderCount < 0)
			{
				PJUtility.SendTraceTag(1980436u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Ignoring the number of pending tasks updates to approve. Return value was: {0}", reminderCount);
			}
			else
			{
				num += reminderCount;
				flag = true;
			}
		}
		if (ShowTimesheetsFromResourcesPendingApproval)
		{
			int reminderCount2 = GetReminderCount(Reminders.Type.AdminTimesheetsPendingApprovalReminder);
			if (reminderCount2 < 0)
			{
				PJUtility.SendTraceTag(1980437u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Ignoring the number of pending timesheets to approve. Return value was: {0}", reminderCount2);
			}
			else
			{
				num += reminderCount2;
				flag = true;
			}
		}
		if (ShowProjectTimesheetLinesPendingApproval)
		{
			int reminderCount3 = GetReminderCount(Reminders.Type.ProjectTimesheetLinesPendingApprovalReminder);
			if (reminderCount3 < 0)
			{
				PJUtility.SendTraceTag(1980438u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Ignoring the number of project timesheet lines pending approval. Return value was: {0}", reminderCount3);
			}
			else
			{
				num += reminderCount3;
				flag = true;
			}
		}
		if (ShowAdminTimeOffRequestsToApprove)
		{
			int reminderCount4 = GetReminderCount(Reminders.Type.AdminTimeOffRequestsToApproveReminder);
			switch (reminderCount4)
			{
			case -2:
				PJUtility.SendTraceTag(1980439u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Error occurred fetching the number of time off requests to approve. Return value was: {0}", reminderCount4);
				break;
			case -1:
				PJUtility.SendTraceTag(1980440u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Ignoring the number of time off requests to approve. Return value was: {0}", reminderCount4);
				break;
			case -3:
			case 0:
				flag = true;
				break;
			default:
				num = ((reminderCount4 <= 0) ? (num + (-reminderCount4 - 3)) : (num + reminderCount4));
				flag = true;
				break;
			}
		}
		if (flag)
		{
			PWATilesViewWebPart remindersTile = _remindersTile;
			TileData val = new TileData();
			val.ID = _tilesIndex;
			val.TileOrder = _tilesIndex++;
			val.Title = FormatReminderTileTitle("REMIND_APPROVALS_HEADING", "REMIND_APPROVALS_COUNT", "REMIND_APPROVALS_COUNT_INTERVALS", num);
			val.Description = string.Empty;
			val.BackgroundImageLocation = _imageLocation;
			val.LaunchBehavior = (TileLaunchBehavior)0;
			val.LinkLocation = PjContext.GetWebPartPageUrl("Approvals.aspx");
			val.BackgroundImageClusterLeft = ClusteredImageDimensions.Reminders.X[5];
			val.BackgroundImageClusterTop = ClusteredImageDimensions.Reminders.Y[5];
			remindersTile.AddTile(val);
		}
	}

	private void GetTimesheetReminders()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		if (ShowMyUnsubmittedTimesheets)
		{
			int reminderCount = GetReminderCount(Reminders.Type.TimesheetLateReminder);
			if (reminderCount < 0)
			{
				PJUtility.SendTraceTag(1980441u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Ignoring the number of unsubmitted timesheets. Return value was: {0}", reminderCount);
				return;
			}
			PWATilesViewWebPart remindersTile = _remindersTile;
			TileData val = new TileData();
			val.ID = _tilesIndex;
			val.TileOrder = _tilesIndex++;
			val.Title = FormatReminderTileTitle("REMIND_TIMESHEETS_HEADING", "REMIND_TIMESHEETS_COUNT", "REMIND_TIMESHEETS_COUNT_INTERVALS", reminderCount);
			val.BackgroundImageLocation = _imageLocation;
			val.Description = string.Empty;
			val.LaunchBehavior = (TileLaunchBehavior)0;
			val.LinkLocation = PjContext.GetPWAPageUrl("timesheet/mytssummary.aspx");
			val.BackgroundImageClusterLeft = ClusteredImageDimensions.Reminders.X[3];
			val.BackgroundImageClusterTop = ClusteredImageDimensions.Reminders.Y[3];
			remindersTile.AddTile(val);
		}
	}

	private void GetTeamTimesheetReminders()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		if (ShowLateTimesheetsFromResources)
		{
			int reminderCount = GetReminderCount(Reminders.Type.TimesheetResourceLateReminder);
			if (reminderCount < 0)
			{
				PJUtility.SendTraceTag(1980442u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Ignoring the number of late timesheets. Return value was: {0}", reminderCount);
				return;
			}
			PWATilesViewWebPart remindersTile = _remindersTile;
			TileData val = new TileData();
			val.ID = _tilesIndex;
			val.TileOrder = _tilesIndex++;
			val.Title = FormatReminderTileTitle("REMIND_TEAM_TIMESHEETS_HEADING", "REMIND_TEAM_TIMESHEETS_COUNT", "REMIND_TEAM_TIMESHEETS_COUNT_INTERVALS", reminderCount);
			val.BackgroundImageLocation = _imageLocation;
			val.Description = string.Empty;
			val.LaunchBehavior = (TileLaunchBehavior)0;
			val.LinkLocation = PjContext.GetPWAPageUrl("Timesheet/TimesheetHistory.aspx");
			val.BackgroundImageClusterLeft = ClusteredImageDimensions.Reminders.X[4];
			val.BackgroundImageClusterTop = ClusteredImageDimensions.Reminders.Y[4];
			remindersTile.AddTile(val);
		}
	}

	private void GetTasksReminders()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		if (ShowNewTasksAssignedToMe)
		{
			int reminderCount = GetReminderCount(Reminders.Type.TaskReminder);
			if (reminderCount < 0)
			{
				PJUtility.SendTraceTag(1980443u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Ignoring the number of new tasks. Return value was: {0}", reminderCount);
				return;
			}
			PWATilesViewWebPart remindersTile = _remindersTile;
			TileData val = new TileData();
			val.ID = _tilesIndex;
			val.TileOrder = _tilesIndex++;
			val.Title = FormatReminderTileTitle("REMIND_TASKS_HEADING", "REMIND_TASKS_COUNT", "REMIND_TASKS_COUNT_INTERVALS", reminderCount);
			val.Description = string.Empty;
			val.BackgroundImageLocation = _imageLocation;
			val.LaunchBehavior = (TileLaunchBehavior)0;
			val.LinkLocation = PjContext.GetWebPartPageUrl("Tasks.aspx");
			val.BackgroundImageClusterLeft = ClusteredImageDimensions.Reminders.X[2];
			val.BackgroundImageClusterTop = ClusteredImageDimensions.Reminders.Y[2];
			remindersTile.AddTile(val);
		}
	}

	private void GetStatusReportsReminders()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		if (ShowOverdueStatusReports)
		{
			int reminderCount = GetReminderCount(Reminders.Type.StatusReportReminder);
			if (reminderCount < 0)
			{
				PJUtility.SendTraceTag(1980444u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Ignoring the number of overdue status reports. Return value was: {0}", reminderCount);
				return;
			}
			PWATilesViewWebPart remindersTile = _remindersTile;
			TileData val = new TileData();
			val.ID = _tilesIndex;
			val.TileOrder = _tilesIndex++;
			val.Title = FormatReminderTileTitle("REMIND_SR_HEADING", "REMIND_SR_COUNT", "REMIND_SR_COUNT_INTERVALS", reminderCount);
			val.BackgroundImageLocation = _imageLocation;
			val.Description = string.Empty;
			val.LaunchBehavior = (TileLaunchBehavior)0;
			val.LinkLocation = PjContext.GetPWAPageUrl("StatusReports/SRArchive.aspx");
			val.BackgroundImageClusterLeft = ClusteredImageDimensions.Reminders.X[8];
			val.BackgroundImageClusterTop = ClusteredImageDimensions.Reminders.Y[8];
			remindersTile.AddTile(val);
		}
	}

	private void GetIssuesAndRisksReminders()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		if (ShowIssuesAssignedToMe)
		{
			int reminderCount = GetReminderCount(Reminders.Type.IssueReminder);
			if (reminderCount < 0)
			{
				PJUtility.SendTraceTag(1980445u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Ignoring the number of active issues assigned to you. Return value was: {0}", reminderCount);
			}
			else
			{
				PWATilesViewWebPart remindersTile = _remindersTile;
				TileData val = new TileData();
				val.ID = _tilesIndex;
				val.TileOrder = _tilesIndex++;
				val.Title = FormatReminderTileTitle("REMIND_ISSUES_HEADING", "REMIND_ISSUES_COUNT", "REMIND_ISSUES_COUNT_INTERVALS", reminderCount);
				val.BackgroundImageLocation = _imageLocation;
				val.Description = string.Empty;
				val.LaunchBehavior = (TileLaunchBehavior)0;
				val.LinkLocation = PjContext.GetWebPartPageUrl("IssuesAndRisks.aspx");
				val.BackgroundImageClusterLeft = ClusteredImageDimensions.Reminders.X[6];
				val.BackgroundImageClusterTop = ClusteredImageDimensions.Reminders.Y[6];
				remindersTile.AddTile(val);
			}
		}
		if (ShowRisksAssignedToMe)
		{
			int reminderCount2 = GetReminderCount(Reminders.Type.RiskReminder);
			if (reminderCount2 < 0)
			{
				PJUtility.SendTraceTag(1980446u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Ignoring the number of active risks assigned to you. Return value was: {0}", reminderCount2);
				return;
			}
			PWATilesViewWebPart remindersTile2 = _remindersTile;
			TileData val2 = new TileData();
			val2.ID = _tilesIndex;
			val2.TileOrder = _tilesIndex++;
			val2.Title = FormatReminderTileTitle("REMIND_RISKS_HEADING", "REMIND_RISKS_COUNT", "REMIND_RISKS_COUNT_INTERVALS", reminderCount2);
			val2.BackgroundImageLocation = _imageLocation;
			val2.Description = string.Empty;
			val2.LaunchBehavior = (TileLaunchBehavior)0;
			val2.LinkLocation = PjContext.GetWebPartPageUrl("IssuesAndRisks.aspx");
			val2.BackgroundImageClusterLeft = ClusteredImageDimensions.Reminders.X[7];
			val2.BackgroundImageClusterTop = ClusteredImageDimensions.Reminders.Y[7];
			remindersTile2.AddTile(val2);
		}
	}

	private static string FormatReminderTileTitle(string heading, string rowFormat, string rowInterval, int count)
	{
		return string.Format(CultureInfo.CurrentUICulture, "{0}: {1}", new object[2]
		{
			PJUtility.GetLocalizedString(heading),
			string.Format(SPLocUtility.GetLocalizedCountValue(PJUtility.GetLocalizedString(rowFormat), PJUtility.GetLocalizedString(rowInterval), count), count)
		});
	}

	private void SetTilesViewProperties()
	{
		if (string.IsNullOrEmpty(BaseViewID))
		{
			BaseViewID = 10.ToString(CultureInfo.InvariantCulture);
		}
		((TilesViewWebPart)_remindersTile).BaseViewID = BaseViewID;
		_remindersTile.SetViewTitle(((Part)(object)this).Title);
	}

	private string GetClusterImageLocation()
	{
		return string.Format(CultureInfo.InvariantCulture, "/{0}/{1}/images/pwagettingstarted.png", new object[2]
		{
			SPUtility.ContextLayoutsFolder,
			Thread.CurrentThread.CurrentUICulture.LCID
		});
	}

	private ITemplate GetRemindersEditorTemplate()
	{
		if (PWAPartTemplates == null)
		{
			LoadTemplates();
			ULS.ShipAssertTag(2229191u, ULSCat.msoulscat_PS_ProjectWebAccess, PWAPartTemplates != null, "Could not load PWAPartTemplates when attempting to edit the Reminders Web Part");
		}
		if (PWAPartTemplates != null)
		{
			if (!PWAPartTemplates.TryGetValue("RemindersPartEditor", out var value))
			{
				ULS.SendTraceTag(2229192u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Unexpected, "Cannot find the template for the Reminders WebPart");
				return null;
			}
			return value.Template;
		}
		return null;
	}

	private void PreFetchCommonJSFiles()
	{
		string text = PJUtility.PWALibraryPath("ps.core.js");
		string text2 = PJUtility.PWALibraryPath("ps.projectmanagers.js");
		string text3 = PJUtility.PWALibraryPath("ps.teammembers.js");
		string text4 = PJUtility.PWALibraryPath("ps.resourcemanagers.js");
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, text, false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, text2, false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, text3, false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, text4, false);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "LoadScriptFile" + text, PJUtility.FormatString("SP.SOD.executeFunc('{0}', 'ProjectServer.Imported.ScriptUtility', null);", text));
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "LoadScriptFile" + text2, PJUtility.FormatString("SP.SOD.executeFunc('{0}', 'ProjectServer.Ribbon.ProjectDetailPagesComponent', null);", text2));
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "LoadScriptFile" + text3, PJUtility.FormatString("SP.SOD.executeFunc('{0}', 'ProjectServer.Ribbon.MyTimesheetsComponent', null);", text3));
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "LoadScriptFile" + text4, PJUtility.FormatString("SP.SOD.executeFunc('{0}', 'ProjectServer.Ribbon.ResourceCenterComponent', null);", text4));
	}
}
