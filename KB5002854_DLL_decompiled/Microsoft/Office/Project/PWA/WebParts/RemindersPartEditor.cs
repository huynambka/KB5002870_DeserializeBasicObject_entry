using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.PWA.WebParts;

public class RemindersPartEditor : EditorPart
{
	private ITemplate _template;

	protected CheckBox chkShowProjectLinks;

	protected CheckBox chkShowReportsLinks;

	protected CheckBox chkMyTasks;

	protected CheckBox chkMyUnsubmittedTimesheets;

	protected CheckBox chkLateTimesheetsFromResources;

	protected CheckBox chkPendingApprovals;

	protected CheckBox chkPendingTimesheetResources;

	protected CheckBox chkTimeOff;

	protected CheckBox chkTimesheetLines;

	protected CheckBox chkIssues;

	protected CheckBox chkRisks;

	protected CheckBox chkStatusReports;

	public RemindersPartEditor(ITemplate template)
	{
		_template = template;
		ID = "RemindersPartEditorID";
		Title = PJUtility.GetLocalizedString("WEBPARTS_REMINDERSPART_EDITOR_TITLE");
		ULS.ShipAssertTag(2229193u, ULSCat.msoulscat_PS_ProjectWebAccess, template != null);
	}

	protected override void OnInit(EventArgs e)
	{
		Controls.Clear();
		PlaceHolder placeHolder = new PlaceHolder();
		_template.InstantiateIn(placeHolder);
		Controls.Add(placeHolder);
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		InitControls();
		base.OnLoad(e);
	}

	public override bool ApplyChanges()
	{
		EnsureChildControls();
		InitControls();
		if (!(base.WebPartToEdit is RemindersPart remindersPart))
		{
			ULS.SendTraceTag(2229194u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Unexpected, "Reminders WebPart is null");
			return false;
		}
		SaveChanges(remindersPart);
		return true;
	}

	public override void SyncChanges()
	{
		EnsureChildControls();
		InitControls();
		if (!(base.WebPartToEdit is RemindersPart remindersPart))
		{
			ULS.SendTraceTag(2229195u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Unexpected, "Reminders WebPart is null");
		}
		else
		{
			BindControls(remindersPart);
		}
	}

	private void InitControls()
	{
		chkShowProjectLinks = (CheckBox)FindControl("chkShowProjectLinks");
		chkShowReportsLinks = (CheckBox)FindControl("chkShowReportsLinks");
		chkMyTasks = (CheckBox)FindControl("chkMyTasks");
		chkMyUnsubmittedTimesheets = (CheckBox)FindControl("chkMyUnsubmittedTimesheets");
		chkLateTimesheetsFromResources = (CheckBox)FindControl("chkLateTimesheetsFromResources");
		chkPendingApprovals = (CheckBox)FindControl("chkPendingApprovals");
		chkPendingTimesheetResources = (CheckBox)FindControl("chkPendingTimesheetResources");
		chkTimeOff = (CheckBox)FindControl("chkTimeOff");
		chkTimesheetLines = (CheckBox)FindControl("chkTimesheetLines");
		chkIssues = (CheckBox)FindControl("chkIssues");
		chkRisks = (CheckBox)FindControl("chkRisks");
		chkStatusReports = (CheckBox)FindControl("chkStatusReports");
	}

	private void BindControls(RemindersPart remindersPart)
	{
		chkShowProjectLinks.Checked = remindersPart.ShowProjectLink;
		chkShowReportsLinks.Checked = remindersPart.ShowReportsLink;
		chkMyTasks.Checked = remindersPart.ShowNewTasksAssignedToMe;
		chkMyUnsubmittedTimesheets.Checked = remindersPart.ShowMyUnsubmittedTimesheets;
		chkLateTimesheetsFromResources.Checked = remindersPart.ShowLateTimesheetsFromResources;
		chkPendingApprovals.Checked = remindersPart.ShowTaskUpdatesToApprove;
		chkPendingTimesheetResources.Checked = remindersPart.ShowTimesheetsFromResourcesPendingApproval;
		chkTimeOff.Checked = remindersPart.ShowAdminTimeOffRequestsToApprove;
		chkTimesheetLines.Checked = remindersPart.ShowProjectTimesheetLinesPendingApproval;
		chkIssues.Checked = remindersPart.ShowIssuesAssignedToMe;
		chkRisks.Checked = remindersPart.ShowRisksAssignedToMe;
		chkStatusReports.Checked = remindersPart.ShowOverdueStatusReports;
	}

	private void SaveChanges(RemindersPart remindersPart)
	{
		remindersPart.ShowProjectLink = chkShowProjectLinks.Checked;
		remindersPart.ShowReportsLink = chkShowReportsLinks.Checked;
		remindersPart.ShowNewTasksAssignedToMe = chkMyTasks.Checked;
		remindersPart.ShowMyUnsubmittedTimesheets = chkMyUnsubmittedTimesheets.Checked;
		remindersPart.ShowLateTimesheetsFromResources = chkLateTimesheetsFromResources.Checked;
		remindersPart.ShowTaskUpdatesToApprove = chkPendingApprovals.Checked;
		remindersPart.ShowTimesheetsFromResourcesPendingApproval = chkPendingTimesheetResources.Checked;
		remindersPart.ShowAdminTimeOffRequestsToApprove = chkTimeOff.Checked;
		remindersPart.ShowProjectTimesheetLinesPendingApproval = chkTimesheetLines.Checked;
		remindersPart.ShowIssuesAssignedToMe = chkIssues.Checked;
		remindersPart.ShowRisksAssignedToMe = chkRisks.Checked;
		remindersPart.ShowOverdueStatusReports = chkStatusReports.Checked;
	}
}
