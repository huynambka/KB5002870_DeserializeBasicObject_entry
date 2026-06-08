using System;
using System.Diagnostics;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ADSyncPSGroupsPage : PJWebPage
{
	protected Button _saveAndUpdateBtn;

	protected Label _status;

	protected CheckBox _autoReactivate;

	protected CheckBox _enableScheduledUpdates;

	protected bool _closeWindow;

	public override bool DisabledInSharePointPermissionMode => true;

	protected override PWAMasterPageType PWAMasterPage => PWAMasterPageType.PWADlg;

	protected override void OnInit(EventArgs e)
	{
		((PJDlgMasterPage)((Control)(object)this).Page.Master).OkButton.Click += SaveClick;
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		AddClientIDReferences();
		InitControls();
		LogUserEngagement("ADSyncPSGroups");
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(_saveAndUpdateBtn);
		AddClientIDReference(_status);
	}

	protected override void OnPreLoad(EventArgs e)
	{
		_closeWindow = false;
	}

	private void InitControls()
	{
		if (!((Page)(object)this).IsPostBack && base.PjContext.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageActiveDirectorySettings))
		{
			ADSyncGroupSettings activeDirectorySyncGroupSettings = base.PjContext.PSI.AdminWebService.GetActiveDirectorySyncGroupSettings();
			_status.Text = SPHttpUtility.HtmlEncode(ReadStatusText(activeDirectorySyncGroupSettings.Status, PJUtility.ConvertUtcToLocal(activeDirectorySyncGroupSettings.LastUpdateTime)));
			_autoReactivate.Checked = activeDirectorySyncGroupSettings.AutoReactivateInactiveUsers;
			_enableScheduledUpdates.Checked = activeDirectorySyncGroupSettings.ScheduledUpdates;
		}
	}

	protected void SaveClick(object sender, EventArgs e)
	{
		ADSyncGroupSettings activeDirectorySyncGroupSettings = base.PjContext.PSI.AdminWebService.GetActiveDirectorySyncGroupSettings();
		activeDirectorySyncGroupSettings.AutoReactivateInactiveUsers = _autoReactivate.Checked;
		activeDirectorySyncGroupSettings.ScheduledUpdates = _enableScheduledUpdates.Checked;
		base.PjContext.PSI.AdminWebService.SetActiveDirectorySyncGroupSettings(activeDirectorySyncGroupSettings);
		_closeWindow = true;
	}

	protected void SaveAndUpdateClick(object sender, EventArgs e)
	{
		ADSyncGroupSettings settings = new ADSyncGroupSettings();
		settings.AutoReactivateInactiveUsers = _autoReactivate.Checked;
		settings.ScheduledUpdates = _enableScheduledUpdates.Checked;
		base.PjContext.TryPSITag(1414040u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			psi.AdminWebService.SetActiveDirectorySyncGroupSettings(settings);
			psi.AdminWebService.QueueADSyncJob(PSUtility.NewSequentialUid(), erpSync: false, groupSync: true);
		}, delegate(PSI psi, PSClientError err)
		{
			AddPageError(err);
		}, () => false);
		_closeWindow = true;
	}

	private string ReadStatusText(ADSyncStatus status, DateTime startTime)
	{
		string result = "";
		switch (status)
		{
		case ADSyncStatus.Succeeded:
			result = PJUtility.FormatString(GetLocalizedString("ADMIN_ADSYNCGRP_SYNC_SUCCESS"), base.PjTextConverter.Date.ToString(startTime, DateFormatType.ShortDate), base.PjTextConverter.Date.ToString(startTime, DateFormatType.ShortTime));
			break;
		case ADSyncStatus.InProgress:
			result = PJUtility.FormatString(GetLocalizedString("ADMIN_ADSYNCGRP_INPROGRESS"), base.PjTextConverter.Date.ToString(startTime, DateFormatType.ShortDate), base.PjTextConverter.Date.ToString(startTime, DateFormatType.ShortTime));
			break;
		case ADSyncStatus.NeverRun:
			result = GetLocalizedString("ADMIN_ADSYNCGRP_NEVER_RUN");
			break;
		case ADSyncStatus.Failed:
			result = GetLocalizedString("ADMIN_ADSYNCGRP_FAILED");
			break;
		case ADSyncStatus.PartialFail:
			result = PJUtility.FormatString(GetLocalizedString("ADMIN_ADSYNCGRP_PARTIAL_FAIL"), base.PjTextConverter.Date.ToString(startTime, DateFormatType.ShortDate), base.PjTextConverter.Date.ToString(startTime, DateFormatType.ShortTime));
			break;
		case ADSyncStatus.GroupNotFound:
			result = GetLocalizedString("ADMIN_ADSYNCGRP_GROUP_NOT_FOUND");
			break;
		}
		return result;
	}
}
