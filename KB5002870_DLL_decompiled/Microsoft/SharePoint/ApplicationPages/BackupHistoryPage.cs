using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class BackupHistoryPage : BackupAdminPageBase
{
	protected ButtonSection NextCancelButtonSection;

	protected ToolBar backupStatusToolBar;

	protected Button BtnGetHistory;

	protected Button BtnRestore;

	protected TextBox TxtBackupPath;

	protected bool IsRestore;

	protected Button BtnOk;

	protected Label lbl_ComponentNotSelected;

	protected InputFormCustomValidator CusValBackupPath;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		IsRestore = SPRequestParameterUtility.QueryStringEquals(base.Request, "restore", "1", StringComparison.OrdinalIgnoreCase);
		if (!base.IsBoxAdmin)
		{
			((Control)(object)NextCancelButtonSection).Visible = false;
			((Control)(object)backupStatusToolBar).Visible = false;
		}
		else if (IsRestore)
		{
			((Control)(object)NextCancelButtonSection).Visible = true;
			((Control)(object)backupStatusToolBar).Visible = false;
		}
		else
		{
			((Control)(object)NextCancelButtonSection).Visible = false;
			((Control)(object)backupStatusToolBar).Visible = true;
		}
		if (Page.IsPostBack)
		{
			return;
		}
		BtnOk.Text = SPResource.GetString("BackupUINext", new object[0]);
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "dir");
		if (!string.IsNullOrEmpty(value))
		{
			TxtBackupPath.Text = SPHttpUtility.NoEncode(value);
			return;
		}
		SPBackupRestoreConfigurationSettings val = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
		if (string.IsNullOrEmpty(TxtBackupPath.Text) && !string.IsNullOrEmpty(val.PreviousBackupLocation))
		{
			TxtBackupPath.Text = SPHttpUtility.NoEncode(val.PreviousBackupLocation);
		}
	}

	protected void Next_Click(object sender, EventArgs e)
	{
		Restore_Click(sender, e);
	}

	protected void BackupPath_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		string text = TxtBackupPath.Text;
		BackupAdminPageBase.ValidateBackupPath(text, CusValBackupPath, e);
	}

	protected void UpdateDirectory_Click(object sender, EventArgs e)
	{
	}

	protected void GetHistory_Click(object sender, EventArgs e)
	{
		string text = TxtBackupPath.Text;
		try
		{
			if (!BackupAdminPageBase.IsValidDirectory(text))
			{
				return;
			}
		}
		catch
		{
			return;
		}
		string text2 = "/_admin/BackupHistory.aspx?dir=" + SPHttpUtility.UrlKeyValueEncode(text);
		SPUtility.Redirect(text2, (SPRedirectFlags)17, Context);
	}

	protected void Restore_Click(object sender, EventArgs e)
	{
		string text = TxtBackupPath.Text;
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "backupselect", (SPRequestParameterSource)1);
		if (string.IsNullOrEmpty(value))
		{
			lbl_ComponentNotSelected.Visible = true;
			return;
		}
		lbl_ComponentNotSelected.Visible = false;
		string text2 = "/_admin/Restore.aspx?dir=" + SPHttpUtility.UrlKeyValueEncode(text) + "&guid=" + SPHttpUtility.UrlKeyValueEncode(value) + "&prevlocation=BackupHistory.aspx";
		string value2 = SPRequestParameterUtility.GetValue(base.Request, "filter", new string[2] { "1", "2" }, StringComparison.Ordinal);
		if (value2 != null)
		{
			text2 = text2 + "&filter=" + value2;
		}
		if (SPRequestParameterUtility.QueryStringEquals(base.Request, "restore", "1", StringComparison.OrdinalIgnoreCase))
		{
			text2 += "&restore=1";
		}
		SPUtility.Redirect(text2, (SPRedirectFlags)17, Context);
	}
}
