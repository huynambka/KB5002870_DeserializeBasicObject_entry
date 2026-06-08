using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class UserSyncSettingsPage : PJWebPage
{
	protected CheckBox _enablePWASync;

	protected CheckBox _enableProjectSiteSync;

	protected CheckBox _enableProjectVisibilityMode;

	protected Label _syncStatus;

	protected PWAButton _saveBtn;

	private Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings _userSyncSettings;

	private int _disabledSyncThreshold;

	private bool _isOffPeakSync;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.UserSyncSettingsPage;
		}
	}

	private bool IsSyncDisabled => _disabledSyncThreshold < base.PjContext.PSI.PWAWebService.ProjectReadProjectList().Project.Count * base.PjContext.PSI.ResourceWebService.ReadUserList(ResourceActiveFilter.Active).Resources.Count;

	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		base.OnPreRender(e);
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		DataSet dataSet = base.PjContext.PSI.PWAWebService.AdminGetUserSyncConfigurations();
		if (dataSet != null)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			_userSyncSettings = (Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings)(short)dataRow["WADMIN_USER_SYNC_SETTING"];
			_disabledSyncThreshold = (int)dataRow["WADMIN_DISABLED_SYNC_THRESHOLD"];
			if (_disabledSyncThreshold < 0)
			{
				_disabledSyncThreshold = int.MaxValue;
			}
			_isOffPeakSync = !dataRow.IsNull("WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID") && (Guid)dataRow["WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID"] != Guid.Empty;
		}
		if (!((Page)(object)this).IsPostBack)
		{
			CheckBox enableProjectSiteSync = _enableProjectSiteSync;
			bool visible = (_enableProjectVisibilityMode.Visible = false);
			enableProjectSiteSync.Visible = visible;
			_enablePWASync.Style["display"] = "block";
			_enableProjectVisibilityMode.Style["padding-" + PJContext.Current.LanguageDirection.left] = "2em";
			_enablePWASync.Checked = CheckUserSyncSettings(Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings.DisablePWA);
			_enableProjectSiteSync.Checked = CheckUserSyncSettings(Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings.DisablePWS);
			_enableProjectVisibilityMode.Checked = CheckUserSyncSettings(Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings.DisablePWS | Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings.DisableVisbilityProjects);
			CheckBox enableProjectSiteSync2 = _enableProjectSiteSync;
			bool enabled = (_enablePWASync.Enabled = !IsSyncDisabled);
			enableProjectSiteSync2.Enabled = enabled;
			_enableProjectVisibilityMode.Enabled = !IsSyncDisabled && _enableProjectSiteSync.Checked;
			CheckBox enableProjectSiteSync3 = _enableProjectSiteSync;
			CheckBox enablePWASync = _enablePWASync;
			ClientIDMode clientIDMode = (_enableProjectVisibilityMode.ClientIDMode = ClientIDMode.Static);
			ClientIDMode clientIDMode3 = (enablePWASync.ClientIDMode = clientIDMode);
			enableProjectSiteSync3.ClientIDMode = clientIDMode3;
			if (IsSyncDisabled)
			{
				_syncStatus.Text = PJUtility.GetLocalizedString("ADMIN_USERSYNC_STATUS_DISABLED_MSG");
			}
			else if (_isOffPeakSync)
			{
				_syncStatus.Text = PJUtility.GetLocalizedString("ADMIN_USERSYNC_STATUS_OFF_PEAK_MSG");
			}
			else
			{
				DateTime lastSyncTime = GetLastSyncTime();
				if (lastSyncTime == DateTime.MinValue)
				{
					_syncStatus.Text = PJUtility.GetLocalizedString("ADMIN_USERSYNC_STATUS_NOT_SYNCED_MSG");
				}
				else
				{
					_syncStatus.Text = PJUtility.GetLocalizedString("ADMIN_USERSYNC_STATUS_LAST_SYNC_MSG", lastSyncTime);
				}
			}
		}
		_saveBtn.Click += SaveButtonClick;
		LogUserEngagement("UserSyncSettings");
	}

	private void SaveButtonClick(object sender, CommandEventArgs e)
	{
		Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings userSyncSettings = GetTranslatedSyncSettings();
		base.PjContext.TryPSITag(1979911u, new StackFrame(0, fNeedFileInfo: true), delegate
		{
			base.PjContext.PSI.AdminWebService.UpdateUserSyncSetting(userSyncSettings);
			base.CallbackScript.Add(new RedirectPWAPageAction("Admin/Admin.aspx"));
		}, delegate(PSI psi, PSClientError err)
		{
			AddPageError(err);
		}, () => false);
	}

	private DateTime GetLastSyncTime()
	{
		QueueStatusDataSet queueStatusDataSet = base.PjContext.PSI.PWAWebService.QueueSystemReadAllJobStatusForCorrelation(PSPermissionSynchronizer.PreparationCorrelationId);
		IEnumerable<DateTime> source = from r in queueStatusDataSet.Status.Rows.OfType<QueueStatusDataSet.StatusRow>()
			select r.QueueCompletedTime;
		if (source.Any())
		{
			return source.Max();
		}
		return DateTime.MinValue;
	}

	private Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings GetTranslatedSyncSettings()
	{
		if (!_enablePWASync.Checked)
		{
			return Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings.DisablePWA;
		}
		return Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings.Enabled;
	}

	private bool CheckUserSyncSettings(Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings settings)
	{
		return PSPermissionSynchronizer.ComparePSPermissionSyncSettings(_userSyncSettings, settings);
	}
}
