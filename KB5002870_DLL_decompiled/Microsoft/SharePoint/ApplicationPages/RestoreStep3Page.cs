using System;
using System.Text;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class RestoreStep3Page : BackupAdminPageBase
{
	protected Menu MenuViewSelector;

	protected MenuItemTemplate MenuItemConfigurable;

	protected Button BtnOk;

	protected TextBox TxtContentType;

	protected Panel PnlNewNamePanel;

	protected RadioButton RbNew;

	protected RadioButton RbOverwrite;

	protected RadioButton RbConfigurationOnly;

	protected RadioButton RbConfigurationContent;

	protected InputFormSection ConfigurationSettings;

	protected SPBackupRestoreObjectCollection NewPasswordList;

	protected SPBackupRestoreAppNameGroup NewPasswordWithAppPoolList;

	protected Guid RestoreGuid = Guid.Empty;

	protected SPBackupRestoreObject RestoreObject;

	protected override bool AccessibleBySharePointAdminGroup => false;

	protected string GetChangeUrl()
	{
		StringBuilder stringBuilder = new StringBuilder();
		string restoreType = GetRestoreType();
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "dir");
		stringBuilder.AppendFormat("?dir={0}", SPHttpUtility.UrlKeyValueEncode(value));
		string valueCheckType = SPRequestParameterUtility.GetValueCheckType<Guid>(base.Request, "guid");
		stringBuilder.AppendFormat("&guid={0}", SPHttpUtility.UrlKeyValueEncode(valueCheckType));
		stringBuilder.AppendFormat("&backupselect={0}", SPHttpUtility.UrlKeyValueEncode(TxtContentType.Text));
		string value2 = SPRequestParameterUtility.GetValue<string>(base.Request, "prevlocation");
		stringBuilder.AppendFormat("&prevlocation={0}", SPHttpUtility.UrlKeyValueEncode(value2));
		if (!string.IsNullOrEmpty(restoreType))
		{
			stringBuilder.AppendFormat("&restoremethod={0}", SPHttpUtility.UrlKeyValueEncode(restoreType));
		}
		string value3 = SPRequestParameterUtility.GetValue(base.Request, "filter", new string[2] { "1", "2" }, StringComparison.Ordinal);
		if (value3 != null)
		{
			stringBuilder.Append("&filter=" + value3);
		}
		if (SPRequestParameterUtility.QueryStringEquals(base.Request, "restore", "1", StringComparison.OrdinalIgnoreCase))
		{
			stringBuilder.Append("&restore=1");
		}
		return "/_admin/Restore.aspx" + SPHttpUtility.NoEncode((object)stringBuilder);
	}

	protected void Check_Clicked(object sender, EventArgs e)
	{
		if (RbNew.Checked)
		{
			PnlNewNamePanel.Visible = true;
		}
		else if (RbOverwrite.Checked)
		{
			PnlNewNamePanel.Visible = false;
		}
	}

	private string GetRestoreType()
	{
		string result = string.Empty;
		if (RbNew.Checked)
		{
			result = "new";
		}
		else if (RbOverwrite.Checked)
		{
			result = "overwrite";
		}
		return result;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Page.IsPostBack)
		{
			return;
		}
		BtnOk.Text = SPResource.GetString("BackupUIStartRestore", new object[0]);
		RbOverwrite.Attributes["onclick"] = "confirmOverwrite(" + RbOverwrite.ClientID + ", " + RbNew.ClientID + ");";
		RbNew.Attributes["onclick"] = "confirmOverwrite(" + RbOverwrite.ClientID + ", " + RbNew.ClientID + ");";
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "backupselect");
		MenuViewSelector.Text = SPHttpUtility.NoEncode(value);
		TxtContentType.Text = SPHttpUtility.NoEncode(value);
		TxtContentType.Enabled = false;
		TxtContentType.Visible = false;
		string value2 = SPRequestParameterUtility.GetValue<string>(base.Request, "restoremethod");
		if (!string.IsNullOrEmpty(value2))
		{
			if (value2.Equals("new"))
			{
				RbNew.Checked = true;
			}
			else if (value2.Equals("overwrite"))
			{
				RbOverwrite.Checked = true;
			}
		}
		if (!SPRequestParameterUtility.QueryStringEquals(base.Request, "configuration", "true", StringComparison.OrdinalIgnoreCase))
		{
			((Control)(object)ConfigurationSettings).Visible = false;
		}
		else
		{
			Guid valueOrDefault = SPRequestParameterUtility.GetValue<Guid?>(base.Request, "guid").GetValueOrDefault();
			SPBackupRestoreConsoleObject val = SPBackupRestoreConsole.Get(valueOrDefault);
			if (val != null && val.BackupWasConfigurationOnly)
			{
				RbConfigurationOnly.Checked = true;
				((Control)(object)ConfigurationSettings).Visible = false;
			}
		}
		MenuItemConfigurable.ClientOnClickNavigateUrl = GetChangeUrl();
	}

	protected void Previous_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect(GetChangeUrl(), (SPRedirectFlags)17, Context);
	}

	protected void Ok_Click(object sender, EventArgs e)
	{
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected O, but got Unknown
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Invalid comparison between Unknown and I4
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Expected O, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Expected O, but got Unknown
		SPRequestParameterUtility.GetValue<string>(base.Request, "backupselect");
		Guid valueOrDefault = SPRequestParameterUtility.GetValue<Guid?>(base.Request, "guid").GetValueOrDefault();
		SPBackupRestoreConsoleObject val = SPBackupRestoreConsole.Get(valueOrDefault);
		SPBackupRestoreSettings settings = val.Settings;
		SPRestoreSettings val2 = (SPRestoreSettings)(object)((settings is SPRestoreSettings) ? settings : null);
		if (val.IsBackup || val2 == null)
		{
			SPUtility.Redirect("/default.aspx?error=notrestore", (SPRedirectFlags)17, Context);
		}
		if (RbNew.Checked)
		{
			val2.RestoreMethod = (SPRestoreMethodType)2;
		}
		else if (RbOverwrite.Checked)
		{
			val2.RestoreMethod = (SPRestoreMethodType)1;
		}
		if ((int)val2.RestoreMethod == 0)
		{
			throw new SPException(SPResource.GetString("InvalidRestoreMethod", new object[0]));
		}
		SPBackupRestoreObjectCollection val3 = SPBackupRestoreConsole.FindItems(valueOrDefault, TxtContentType.Text);
		SPBackupRestoreObject val4 = null;
		if (val3.Count == 0)
		{
			throw new SPException(SPResource.GetString("BackupItemNotFound", new object[1] { TxtContentType.Text }));
		}
		if (val3.Count > 1)
		{
			throw new SPException(SPResource.GetString("BackupItemTooManyFound", new object[1] { TxtContentType.Text }));
		}
		val4 = val3[0];
		SPBackupRestoreConsoleObject val5 = SPBackupRestoreConsole.Get(valueOrDefault);
		if (val5 == null)
		{
			throw new SPException(SPResource.GetString("BackupRestoreRunning", new object[0]));
		}
		val5.BackupRestore.Settings.ConfigurationOnly = RbConfigurationOnly.Checked;
		val5.BackupRestore.Settings.CurrentCulture = Thread.CurrentThread.CurrentCulture;
		val5.BackupRestore.Settings.CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
		SPBackupRestoreJobDefinition val6 = new SPBackupRestoreJobDefinition(val5.BackupRestore.Settings);
		val5.BackupRestore.Settings.IndividualItem = TxtContentType.Text;
		SPBackupRestoreObjectCollection val7 = null;
		if ((int)val2.RestoreMethod == 2)
		{
			val7 = SPBackupRestoreConsole.GetRestoreRenameList(valueOrDefault, val4);
		}
		if (val7 != null)
		{
			for (int i = 0; i < val7.Count; i++)
			{
				SPBackupRestoreObject val8 = val7[i];
				SPRestoreRenameObject val9 = new SPRestoreRenameObject(val6);
				foreach (SPBackupRestoreParameter parameter in val8.Information.Parameters)
				{
					if (parameter.HasInputDescription)
					{
						string text = $"{i}|||{parameter.Key}|||{SPHttpUtility.NoEncode((object)val8)}";
						val9.SetInputValue(parameter.Key, SPRequestParameterUtility.GetValue<string>(base.Request, text, (SPRequestParameterSource)1));
					}
				}
				val6.AddRestoreRenameObject(val8.Id, val9);
			}
		}
		ExtractUsernamePassword(valueOrDefault, val4, val6);
		((SPJobDefinition)val6).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
		try
		{
			((SPPersistedObject)val6).Update();
		}
		catch
		{
			ULSEvent.eventWSSBackupTimerCreationFailure.Send();
			throw new SPException(SPResource.GetString("BackupRestoreAlreadyInList", new object[0]));
		}
		string text2 = "/_admin/BackupStatus.aspx?guid=" + SPHttpUtility.UrlKeyValueEncode(valueOrDefault.ToString());
		SPUtility.Redirect(text2, (SPRedirectFlags)17, Context);
	}

	private void ExtractUsernamePassword(Guid guid, SPBackupRestoreObject node, SPBackupRestoreJobDefinition job)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		SPBackupRestoreObjectCollection userNamePasswordList = SPBackupRestoreConsole.GetUserNamePasswordList(guid, node);
		if (userNamePasswordList == null || userNamePasswordList.Count <= 0)
		{
			return;
		}
		SPBackupRestoreAppNameGroup val = SPBackupRestoreConsole.ReOrderRenameListByAppPool(userNamePasswordList);
		string[] appPools = val.GetAppPools();
		int i;
		for (i = 0; i < appPools.Length; i++)
		{
			SPBackupRestoreObject[] restoreObjectsByAppPool = val.getRestoreObjectsByAppPool(appPools[i]);
			string text = ((object)restoreObjectsByAppPool[restoreObjectsByAppPool.Length - 1]).ToString();
			string value = SPRequestParameterUtility.GetValue<string>(base.Request, i + "|||username|||" + text, (SPRequestParameterSource)1);
			string value2 = SPRequestParameterUtility.GetValue<string>(base.Request, i + "|||password|||" + text, (SPRequestParameterSource)1);
			for (int j = 0; j < restoreObjectsByAppPool.Length; j++)
			{
				SPBackupRestoreObject val2 = restoreObjectsByAppPool[j];
				bool flag = job.ContainsRenameObject(val2.Id);
				SPRestoreRenameObject val3 = (SPRestoreRenameObject)(flag ? ((object)job[val2.Id]) : ((object)new SPRestoreRenameObject(job)));
				val3.UserName = value;
				val3.Password = value2;
				if (val2.IBackupRestore is SPWebApplication && !RbConfigurationOnly.Checked && j == 0)
				{
					VerifyUserPassword(val2.Information, val3);
				}
				if (!flag)
				{
					job.AddRestoreRenameObject(val2.Id, val3);
				}
			}
		}
		SPBackupRestoreObject[] nullAppPoolList = val.getNullAppPoolList();
		foreach (SPBackupRestoreObject val4 in nullAppPoolList)
		{
			bool flag2 = job.ContainsRenameObject(val4.Id);
			SPRestoreRenameObject val5 = (SPRestoreRenameObject)(flag2 ? ((object)job[val4.Id]) : ((object)new SPRestoreRenameObject(job)));
			string text2 = "|||" + ((object)val4).ToString();
			string text3 = i + "|||";
			val5.UserName = SPRequestParameterUtility.GetValue<string>(base.Request, text3 + "username" + text2, (SPRequestParameterSource)1);
			val5.Password = SPRequestParameterUtility.GetValue<string>(base.Request, text3 + "password" + text2, (SPRequestParameterSource)1);
			if (val4.IBackupRestore is SPWebApplication && !RbConfigurationOnly.Checked)
			{
				VerifyUserPassword(val4.Information, val5);
			}
			if (!flag2)
			{
				job.AddRestoreRenameObject(val4.Id, val5);
			}
			i++;
		}
	}

	private void VerifyUserPassword(SPBackupRestoreInformation info, SPRestoreRenameObject renameObj)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(renameObj.UserName) && string.IsNullOrEmpty(renameObj.Password))
		{
			bool flag = false;
			string parameter = info.GetParameter("ApplicationPoolId");
			if (!string.IsNullOrEmpty(parameter))
			{
				SPIisApplicationPool val = new SPIisApplicationPool(parameter);
				try
				{
					if (!((SPMetabaseObject)val).Exists)
					{
						ULS.SendTraceTag(1701345331u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Backup_Restore, (ULSTraceLevel)50, "Backup object password is missing");
						throw new SPException(SPResource.GetString("PasswordIncorrect", new object[1] { renameObj.UserName }));
					}
					renameObj.Password = SPSecureString.ToString(val.Password);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
		string userName = renameObj.UserName;
		SPFarm.ValidateLogonAccount(ref userName, SPSecureString.FromString(renameObj.Password));
	}
}
