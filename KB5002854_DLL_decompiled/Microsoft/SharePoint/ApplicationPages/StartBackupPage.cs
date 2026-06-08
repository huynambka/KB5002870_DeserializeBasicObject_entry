using System;
using System.Runtime.InteropServices;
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

public class StartBackupPage : BackupAdminPageBase
{
	protected Menu MenuViewSelector;

	protected MenuItemTemplate MenuItemConfigurable;

	protected TextBox TxtBackupPath;

	protected TextBox TxtContentType;

	protected Button BtnOk;

	protected RadioButton RbFull;

	protected RadioButton RbDifferential;

	protected RadioButton RbConfigurationOnly;

	protected RadioButton RbConfigurationContent;

	protected Label LblDiskSize;

	protected InputFormSection ConfigurationSettings;

	private SPBackupRestoreObject m_Node;

	private Guid m_Guid;

	protected InputFormCustomValidator CusValBackupPath;

	private static readonly string BYTE = "B";

	private static readonly string[] SIZE = new string[4] { "K", "M", "G", "T" };

	protected override bool AccessibleBySharePointAdminGroup => false;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "backupselect");
		MenuViewSelector.Text = SPHttpUtility.NoEncode(value);
		if (string.IsNullOrEmpty(value))
		{
			SPUtility.Redirect("/_admin/Backup.aspx?error=nobackupselect", (SPRedirectFlags)17, Context);
		}
		SPBackupRestoreConfigurationSettings val = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
		if (string.IsNullOrEmpty(TxtBackupPath.Text) && !string.IsNullOrEmpty(val.PreviousBackupLocation))
		{
			TxtBackupPath.Text = SPHttpUtility.NoEncode(val.PreviousBackupLocation);
		}
		if (!Page.IsPostBack)
		{
			BtnOk.Text = SPResource.GetString("BackupUIStartBackup", new object[0]);
			string value2 = SPRequestParameterUtility.GetValue<string>(base.Request, "dir");
			if (!string.IsNullOrEmpty(value2))
			{
				TxtBackupPath.Text = SPHttpUtility.NoEncode(value2);
			}
			string value3 = SPRequestParameterUtility.GetValue<string>(base.Request, "backuptype");
			if (!string.IsNullOrEmpty(value3))
			{
				if (value3.Equals("full"))
				{
					RbFull.Checked = true;
				}
				else if (value3.Equals("differential"))
				{
					RbDifferential.Checked = true;
				}
			}
			if (!SPRequestParameterUtility.QueryStringEquals(base.Request, "configuration", "true", StringComparison.OrdinalIgnoreCase))
			{
				((Control)(object)ConfigurationSettings).Visible = false;
			}
			TxtContentType.Text = SPHttpUtility.NoEncode(value);
			TxtContentType.Enabled = false;
			TxtContentType.Visible = false;
			SPBackupRestoreSettings backupSettings = (SPBackupRestoreSettings)(object)SPBackupRestoreSettings.GetBackupSettings("\\", "full");
			Guid guid = SPBackupRestoreConsole.CreateBackupRestore(backupSettings);
			SPBackupRestoreObjectCollection val2 = SPBackupRestoreConsole.FindItems(guid, TxtContentType.Text);
			if (val2 == null || val2.Count == 0)
			{
				LblDiskSize.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("DiskSpaceError", new object[0]));
			}
			else
			{
				LblDiskSize.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("DiskSpaceRequired", new object[1] { ConvertBytesToString(SPBackupRestoreConsole.DiskSizeRequired(guid, val2[0])) }));
			}
			LblDiskSize.Visible = true;
			SPBackupRestoreConsole.Remove(guid);
		}
		MenuItemConfigurable.ClientOnClickNavigateUrl = GetChangeUrl();
	}

	protected void Previous_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect(GetChangeUrl(), (SPRedirectFlags)17, Context);
	}

	protected void ConfigurationCheck_Changed(object sender, EventArgs e)
	{
		SPBackupRestoreSettings backupSettings = (SPBackupRestoreSettings)(object)SPBackupRestoreSettings.GetBackupSettings("\\", "full");
		Guid guid = SPBackupRestoreConsole.CreateBackupRestore(backupSettings);
		ulong value = SPBackupRestoreConsole.DiskSizeRequired(guid, RbConfigurationOnly.Checked);
		LblDiskSize.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("DiskSpaceRequired", new object[1] { ConvertBytesToString(value) }));
	}

	protected void BackupPath_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		string text = TxtBackupPath.Text;
		BackupAdminPageBase.ValidateBackupPath(text, CusValBackupPath, e);
		if (!e.IsValid)
		{
			return;
		}
		if (RbDifferential.Checked)
		{
			BackupAdminPageBase.ValidateDifferentialBackup(text, (BaseValidator)(object)CusValBackupPath, e);
			if (!e.IsValid)
			{
				return;
			}
		}
		string backupType = GetBackupType();
		SPBackupRestoreSettings backupSettings = (SPBackupRestoreSettings)(object)SPBackupRestoreSettings.GetBackupSettings(text, backupType);
		backupSettings.IndividualItem = TxtContentType.Text;
		backupSettings.ConfigurationOnly = RbConfigurationOnly.Checked;
		m_Guid = SPBackupRestoreConsole.CreateBackupRestore(backupSettings);
		SPBackupRestoreObjectCollection val = SPBackupRestoreConsole.FindItems(m_Guid, TxtContentType.Text);
		m_Node = null;
		if (val == null || val.Count != 1)
		{
			e.IsValid = false;
			throw new SPException(SPResource.GetString("BackupComponentNotFound", new object[1] { TxtContentType.Text }));
		}
		m_Node = val[0];
		ulong num = 0uL;
		ulong num2 = 0uL;
		ulong num3 = SPBackupRestoreConsole.DiskSizeRequired(m_Guid, m_Node);
		try
		{
			if (SPBackupRestoreConsole.DiskSize(text, ref num, ref num2) == 0)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (5 == lastWin32Error)
				{
					ULSEvent.eventWSSBackupPermFailure.Send(text);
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
				ConvertBytesToString(num3),
				ConvertBytesToString(num)
			}));
			e.IsValid = false;
		}
		else if (num3 == ulong.MaxValue || num == 0)
		{
			((BaseValidator)(object)CusValBackupPath).ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("ErrorReadingDiskSpace", new object[2]
			{
				ConvertBytesToString(num3),
				ConvertBytesToString(num)
			}));
			e.IsValid = false;
		}
		MenuItemConfigurable.ClientOnClickNavigateUrl = GetChangeUrl();
	}

	protected string GetChangeUrl()
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = TxtBackupPath.Text;
		stringBuilder.AppendFormat("?backupselect={0}", SPHttpUtility.UrlKeyValueEncode(TxtContentType.Text));
		stringBuilder.AppendFormat("&backuptype={0}", SPHttpUtility.UrlKeyValueEncode(GetBackupType()));
		if (!string.IsNullOrEmpty(text))
		{
			stringBuilder.AppendFormat("&dir={0}", SPHttpUtility.UrlKeyValueEncode(text));
		}
		return "/_admin/Backup.aspx" + SPHttpUtility.NoEncode((object)stringBuilder);
	}

	private string GetBackupType()
	{
		string result = string.Empty;
		if (RbFull.Checked)
		{
			result = "full";
		}
		else if (RbDifferential.Checked)
		{
			result = "differential";
		}
		return result;
	}

	protected void Ok_Click(object sender, EventArgs e)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (Page.IsValid)
		{
			GetBackupType();
			string text = TxtBackupPath.Text;
			Guid guid = m_Guid;
			SPBackupRestoreConsoleObject val = SPBackupRestoreConsole.Get(guid);
			if (val == null)
			{
				throw new SPException(SPResource.GetString("BackupRestoreRunning", new object[0]));
			}
			val.BackupRestore.Settings.CurrentCulture = Thread.CurrentThread.CurrentCulture;
			val.BackupRestore.Settings.CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
			SPBackupRestoreJobDefinition val2 = new SPBackupRestoreJobDefinition(val.BackupRestore.Settings);
			((SPJobDefinition)val2).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
			try
			{
				((SPPersistedObject)val2).Update();
			}
			catch
			{
				throw new SPException(SPResource.GetString("BackupRestoreAlreadyInList", new object[0]));
			}
			string text2 = "/_admin/BackupStatus.aspx?guid=" + SPHttpUtility.UrlKeyValueEncode(guid.ToString()) + "&dir=" + SPHttpUtility.UrlKeyValueEncode(text);
			SPUtility.Redirect(text2, (SPRedirectFlags)17, Context);
		}
	}

	internal static string ConvertBytesToString(ulong value)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (value < 1024)
		{
			stringBuilder.Append(value);
			stringBuilder.Append(" ");
		}
		else
		{
			double num = value;
			int num2 = 0;
			for (num2 = 0; num2 < SIZE.Length; num2++)
			{
				num /= 1024.0;
				if (num < 1024.0)
				{
					break;
				}
			}
			stringBuilder.Append(num.ToString("F2"));
			stringBuilder.Append(" ");
			stringBuilder.Append(SIZE[num2]);
		}
		stringBuilder.Append(BYTE);
		return stringBuilder.ToString();
	}
}
