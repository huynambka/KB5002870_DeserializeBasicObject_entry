using System;
using System.Security.Permissions;
using System.Threading;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class BackupSchedPage : PJWebPage
{
	protected TextBox _retention;

	protected DropDownList _projectScheduledSelection;

	protected DropDownList _erpScheduledSelection;

	protected DropDownList _cfScheduledSelection;

	protected DropDownList _globalsScheduledSelection;

	protected DropDownList _viewsScheduledSelection;

	protected PWAButton _backupButton;

	protected Button _cancelButton;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.BackupSched;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!base.PjContext.IsCentralAdmin)
		{
			throw new SPException("GENERAL_ERROR_GENERIC_ACCESS_DENIED_PAGE");
		}
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_BACKUPSCHED");
		AddClientIDReferences();
		InitControls();
		if (((Control)(object)this).Page.IsPostBack)
		{
			((Control)(object)this).Page.Validate();
		}
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("BackupSched");
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(_retention);
		AddClientIDReference(_projectScheduledSelection);
		AddClientIDReference(_erpScheduledSelection);
		AddClientIDReference(_cfScheduledSelection);
		AddClientIDReference(_globalsScheduledSelection);
		AddClientIDReference(_viewsScheduledSelection);
		AddClientIDReference(_backupButton);
		AddClientIDReference(_cancelButton);
	}

	private void InitControls()
	{
		_backupButton.AccessKey = "S";
		_cancelButton.AccessKey = "C";
		_cancelButton.Click += Cancel_Click;
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		try
		{
			ArchiveScheduleDataSet archiveScheduleDataSet = base.PjContext.InProc.Archive.ElevatedReadArchiveSchedule();
			if (archiveScheduleDataSet.ArchiveSchedule.Rows.Count > 0)
			{
				ArchiveScheduleDataSet.ArchiveScheduleRow archiveScheduleRow = archiveScheduleDataSet.ArchiveSchedule[0];
				InitItem(archiveScheduleRow.WADMIN_PROJECTS, _projectScheduledSelection);
				InitItem(archiveScheduleRow.WADMIN_ENTERPRISE_RESOURCE_POOL, _erpScheduledSelection);
				InitItem(archiveScheduleRow.WADMIN_ENTERPRISE_CUSTOM_FIELDS, _cfScheduledSelection);
				InitItem(archiveScheduleRow.WADMIN_ENTERPRISE_GLOBAL, _globalsScheduledSelection);
				InitItem(archiveScheduleRow.WADMIN_VIEW_DEFINITIONS, _viewsScheduledSelection);
				_retention.Text = archiveScheduleRow.WADMIN_ARCHIVE_RETENTION.ToString(Thread.CurrentThread.CurrentCulture);
			}
		}
		catch (SoapException e)
		{
			AddPageError(new PSClientError(e));
		}
	}

	private static void InitItem(long enabledFlag, DropDownList backup)
	{
		backup.SelectedValue = ((enabledFlag == 0) ? "0" : "1");
	}

	private static int GetItem(DropDownList backup)
	{
		if (!(backup.SelectedValue == "1"))
		{
			return 0;
		}
		return 1;
	}

	protected void SaveButton_OnClick(object sender, CommandEventArgs e)
	{
		ArchiveScheduleDataSet archiveScheduleDataSet = new ArchiveScheduleDataSet();
		ArchiveScheduleDataSet.ArchiveScheduleDataTable archiveSchedule = archiveScheduleDataSet.ArchiveSchedule;
		ArchiveScheduleDataSet.ArchiveScheduleRow archiveScheduleRow = archiveSchedule.NewArchiveScheduleRow();
		archiveScheduleRow.WADMIN_PROJECTS = GetItem(_projectScheduledSelection);
		archiveScheduleRow.WADMIN_ENTERPRISE_RESOURCE_POOL = GetItem(_erpScheduledSelection);
		archiveScheduleRow.WADMIN_ENTERPRISE_CUSTOM_FIELDS = GetItem(_cfScheduledSelection);
		archiveScheduleRow.WADMIN_ENTERPRISE_GLOBAL = GetItem(_globalsScheduledSelection);
		archiveScheduleRow.WADMIN_SYSTEM_SETTINGS = 0L;
		archiveScheduleRow.WADMIN_CATEGORY_GROUP = 0L;
		archiveScheduleRow.WADMIN_VIEW_DEFINITIONS = GetItem(_viewsScheduledSelection);
		archiveScheduleRow.WADMIN_ARCHIVE_RETENTION = short.Parse(_retention.Text, Thread.CurrentThread.CurrentCulture);
		archiveSchedule.AddArchiveScheduleRow(archiveScheduleRow);
		try
		{
			base.PjContext.InProc.Archive.ElevatedUpdateArchiveSchedule(archiveScheduleDataSet);
			base.CallbackScript.Add(new RedirectPWAPageAction("Admin/Admin.aspx?" + base.PjContext.SiteIdParameter));
		}
		catch (SoapException e2)
		{
			AddPageError(new PSClientError(e2));
		}
	}

	private void Cancel_Click(object sender, EventArgs e)
	{
		base.PjContext.RedirectPWAPage("Admin/Admin.aspx?" + base.PjContext.SiteIdParameter);
	}
}
