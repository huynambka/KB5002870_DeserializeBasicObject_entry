using System;
using System.Globalization;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class BackupSettingsPage : BackupAdminPageBase
{
	protected Button BtnOk;

	protected InputFormCustomValidator CusValBackupPath;

	protected InputFormCustomValidator CusValBackupThreads;

	protected TextBox TxtBackupPath;

	protected TextBox TxtBackupThreads;

	protected TextBox TxtRestoreThreads;

	protected SPBackupRestoreConfigurationSettings Settings;

	protected override bool AccessibleBySharePointAdminGroup => false;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if ((SPPersistedObject)(object)Settings == (SPPersistedObject)null)
		{
			Settings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
		}
		if (!Page.IsPostBack)
		{
			TxtBackupPath.Text = Settings.PreviousBackupLocation;
			TxtBackupThreads.Text = Settings.BackupThreads.ToString(CultureInfo.InvariantCulture);
			TxtRestoreThreads.Text = Settings.RestoreThreads.ToString(CultureInfo.InvariantCulture);
		}
	}

	protected void BackupPath_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		string text = TxtBackupPath.Text;
		if (!string.IsNullOrEmpty(text))
		{
			BackupAdminPageBase.ValidateBackupPath(text, CusValBackupPath, e);
		}
	}

	protected void RestoreThreads_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		ValidateThreadNumber(e, TxtRestoreThreads.Text);
	}

	protected void BackupThreads_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		ValidateThreadNumber(e, TxtBackupThreads.Text);
	}

	private void ValidateThreadNumber(ServerValidateEventArgs e, string threads)
	{
		try
		{
			int num = int.Parse(threads, CultureInfo.InvariantCulture);
			if (num < 1 || num > 10)
			{
				e.IsValid = false;
			}
		}
		catch
		{
			e.IsValid = false;
		}
	}

	protected void Ok_Click(object sender, EventArgs e)
	{
		if (Page.IsValid)
		{
			if ((SPPersistedObject)(object)Settings == (SPPersistedObject)null)
			{
				Settings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
			}
			Settings.PreviousBackupLocation = TxtBackupPath.Text;
			Settings.BackupThreads = int.Parse(TxtBackupThreads.Text, CultureInfo.InvariantCulture);
			Settings.RestoreThreads = int.Parse(TxtRestoreThreads.Text, CultureInfo.InvariantCulture);
			((SPPersistedObject)Settings).Update();
			SPUtility.Redirect(PageToRedirectOnCancel, (SPRedirectFlags)17, Context);
		}
	}
}
