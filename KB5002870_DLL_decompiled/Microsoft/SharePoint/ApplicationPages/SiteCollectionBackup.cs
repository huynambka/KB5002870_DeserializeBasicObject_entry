using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SiteCollectionBackup : SiteBackupExportPageBase
{
	protected SiteAdministrationSelector SiteSelector;

	protected TextBox TxtBackupPath;

	protected InputFormCustomValidator CusValBackupPath;

	protected CheckBox CBOverwrite;

	protected Button BtnOk;

	private SPContentDatabase m_Database;

	protected string Filename => TxtBackupPath.Text.Trim();

	public SPContentDatabase UnattachedDatabase
	{
		get
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected O, but got Unknown
			if ((SPPersistedObject)(object)m_Database == (SPPersistedObject)null)
			{
				m_Database = (SPContentDatabase)Page.Session["UnattachedContentDatabase"];
			}
			return m_Database;
		}
	}

	protected void Ok_Click(object sender, EventArgs e)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		if (!Page.IsValid)
		{
			return;
		}
		SPSite val = null;
		string text = base.Request["IsUnattached"];
		if (!string.IsNullOrEmpty(text) && text == "1")
		{
			if ((SPPersistedObject)(object)UnattachedDatabase == (SPPersistedObject)null)
			{
				SPUtility.Redirect("UnattachedDbSelect.aspx?error=nodb", (SPRedirectFlags)17, Context);
			}
			SiteSelector.UseContentDatabaseOnly = true;
			SiteSelector.ContentDatabase = UnattachedDatabase;
		}
		if (((Control)(object)SiteSelector).Visible && ((ContextSelector<SPSiteAdministration>)(object)SiteSelector).CurrentItem != null)
		{
			val = ((ContextSelector<SPSiteAdministration>)(object)SiteSelector).CurrentItem.Site;
		}
		SPJobDefinition val2 = (SPJobDefinition)new SPSiteCollectionBackupJobDefinition(val, Filename, CBOverwrite.Checked);
		val2.Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
		try
		{
			((SPPersistedObject)val2).Update();
		}
		catch
		{
			throw new SPException(SPResource.GetString("BackupRestoreAlreadyInList", new object[0]));
		}
		SPUtility.Redirect("SiteBackupOrExportStatus.aspx", (SPRedirectFlags)17, Context);
	}

	protected void BackupPath_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if (string.IsNullOrEmpty(Filename))
		{
			e.IsValid = false;
			((BaseValidator)(object)CusValBackupPath).ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("MissingRequiredField", new object[0]));
			return;
		}
		if (File.Exists(Filename) && !CBOverwrite.Checked)
		{
			e.IsValid = false;
			((BaseValidator)(object)CusValBackupPath).ErrorMessage = SPResource.GetString("BackupFileAlreadyExists", new object[1] { Filename });
			return;
		}
		if (Directory.Exists(Filename))
		{
			e.IsValid = false;
			((BaseValidator)(object)CusValBackupPath).ErrorMessage = SPResource.GetString("BackupFileIsExistingDirectory", new object[1] { Filename });
			return;
		}
		string directoryName = Path.GetDirectoryName(Filename);
		BackupAdminPageBase.ValidateBackupPath(directoryName, CusValBackupPath, e);
		if (!e.IsValid)
		{
			return;
		}
		ulong num = 0uL;
		ulong num2 = 0uL;
		ulong num3 = 0uL;
		try
		{
			if (SPBackupRestoreConsole.DiskSize(directoryName, ref num, ref num2) == 0)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (5 == lastWin32Error)
				{
					ULSEvent.eventWSSBackupPermFailure.Send(directoryName);
				}
			}
		}
		catch
		{
			num = (num2 = 0uL);
		}
		if (num3 > num)
		{
			((BaseValidator)(object)CusValBackupPath).ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("NotEnoughDiskSpace", new object[2]
			{
				StartBackupPage.ConvertBytesToString(num3),
				StartBackupPage.ConvertBytesToString(num)
			}));
			e.IsValid = false;
		}
		else if (num3 == ulong.MaxValue || num == 0)
		{
			((BaseValidator)(object)CusValBackupPath).ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("ErrorReadingDiskSpace", new object[2]
			{
				StartBackupPage.ConvertBytesToString(num3),
				StartBackupPage.ConvertBytesToString(num)
			}));
			e.IsValid = false;
		}
	}

	protected void Check_Clicked(object sender, EventArgs e)
	{
		string text = "SiteCollectionBackup.aspx";
		if (CBOverwrite.Checked)
		{
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "Overwrite", "1");
		}
		if (!string.IsNullOrEmpty(Filename))
		{
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "Path", Filename);
		}
		string text2 = base.Request["IsUnattached"];
		if (!string.IsNullOrEmpty(text2) && text2 == "1")
		{
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "IsUnattached", "1");
		}
		if (!string.IsNullOrEmpty(base.Request["SiteId"]))
		{
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "SiteId", base.Request["SiteId"]);
		}
		SPUtility.Redirect(text, (SPRedirectFlags)17, Context);
	}

	protected void OnSiteContextChange(object sender, EventArgs e)
	{
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (base.IsPostBack)
		{
			return;
		}
		BtnOk.Text = SPResource.GetString("BackupUIStartBackup", new object[0]);
		if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(base.Request, "Path")))
		{
			TxtBackupPath.Text = SPRequestParameterUtility.GetValue<string>(base.Request, "Path");
		}
		if (SPRequestParameterUtility.QueryStringEquals(base.Request, "Overwrite", "1", StringComparison.OrdinalIgnoreCase))
		{
			CBOverwrite.Checked = true;
		}
		if (SPRequestParameterUtility.QueryStringEquals(base.Request, "IsUnattached", "1", StringComparison.OrdinalIgnoreCase))
		{
			if ((SPPersistedObject)(object)UnattachedDatabase == (SPPersistedObject)null)
			{
				SPUtility.Redirect("UnattachedDbSelect.aspx?error=nodb", (SPRedirectFlags)17, Context);
			}
			SiteSelector.UseContentDatabaseOnly = true;
			SiteSelector.ContentDatabase = UnattachedDatabase;
		}
	}
}
