using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SiteAndListExport : SiteBackupExportPageBase
{
	protected SiteAdministrationSelector SiteSelector;

	protected WebAdministrationSelector WebSelector;

	protected ListAdministrationSelector ListSelector;

	protected TextBox TxtBackupPath;

	protected InputFormCustomValidator CusValBackupPath;

	protected CheckBox CBOverwrite;

	protected CheckBox CBSecurity;

	protected DropDownList DdlExportVersions;

	protected Button BtnOk;

	private SPContentDatabase m_Database;

	protected string Filename => TxtBackupPath.Text.Trim();

	private string FullUrl
	{
		get
		{
			if (ListId != Guid.Empty && ((ContextSelector<SPList>)(object)ListSelector).CurrentItem != null)
			{
				return ((ContextSelector<SPList>)(object)ListSelector).CurrentItem.RootFolder.ServerRelativeUrl;
			}
			if (WebId != Guid.Empty && ((ContextSelector<SPWeb>)(object)WebSelector).CurrentItem != null)
			{
				return ((ContextSelector<SPWeb>)(object)WebSelector).CurrentItem.ServerRelativeUrl;
			}
			return ((ContextSelector<SPSiteAdministration>)(object)SiteSelector).CurrentItem.Site.Url;
		}
	}

	private Guid ListId
	{
		get
		{
			Guid result = Guid.Empty;
			if (!string.IsNullOrEmpty(((ContextSelector<SPList>)(object)ListSelector).CurrentId))
			{
				result = new Guid(((ContextSelector<SPList>)(object)ListSelector).CurrentId);
			}
			return result;
		}
	}

	private Guid WebId
	{
		get
		{
			Guid result = Guid.Empty;
			if (!string.IsNullOrEmpty(((ContextSelector<SPWeb>)(object)WebSelector).CurrentId))
			{
				result = new Guid(((ContextSelector<SPWeb>)(object)WebSelector).CurrentId);
			}
			return result;
		}
	}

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
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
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
		int num = DdlExportVersions.SelectedIndex;
		if (num == 0)
		{
			num = 4;
		}
		SPExportJobDefinition val2 = new SPExportJobDefinition(val, FullUrl, Filename, CBOverwrite.Checked, (SPIncludeVersions)num, CBSecurity.Checked);
		val2.WebId = WebId;
		val2.ListId = ListId;
		((SPJobDefinition)val2).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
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
		string text = "SiteAndListExport.aspx";
		text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "IsExport", "1");
		if (CBOverwrite.Checked)
		{
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "Overwrite", "1");
		}
		if (!string.IsNullOrEmpty(Filename))
		{
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "Path", Filename);
		}
		if (CBSecurity.Checked)
		{
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "IncludeSecurity", "1");
		}
		text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "ExportVersions", DdlExportVersions.SelectedIndex.ToString(CultureInfo.InvariantCulture));
		string text2 = base.Request["IsUnattached"];
		if (!string.IsNullOrEmpty(text2) && text2 == "1")
		{
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "IsUnattached", "1");
		}
		if (!string.IsNullOrEmpty(base.Request["SiteId"]))
		{
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "SiteId", base.Request["SiteId"]);
		}
		if (!string.IsNullOrEmpty(base.Request["WebId"]))
		{
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "WebId", base.Request["WebId"]);
		}
		if (!string.IsNullOrEmpty(base.Request["ListId"]))
		{
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "ListId", base.Request["ListId"]);
		}
		SPUtility.Redirect(text, (SPRedirectFlags)17, Context);
	}

	protected void OnSiteContextChange(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SiteAdministrationSelector val = (SiteAdministrationSelector)sender;
		if (string.IsNullOrEmpty(((ContextSelector<SPSiteAdministration>)(object)val).CurrentId))
		{
			((WebControl)(object)WebSelector).Enabled = false;
		}
		else
		{
			((WebControl)(object)WebSelector).Enabled = true;
		}
	}

	protected void OnWebContextChange(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		WebAdministrationSelector val = (WebAdministrationSelector)sender;
		if (string.IsNullOrEmpty(((ContextSelector<SPWeb>)(object)val).CurrentId))
		{
			((WebControl)(object)ListSelector).Enabled = false;
		}
		else
		{
			((WebControl)(object)ListSelector).Enabled = true;
		}
	}

	protected void OnListContextChange(object sender, EventArgs e)
	{
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		WebSelector.SiteSelector = SiteSelector;
		((ContextSelector<SPWeb>)(object)WebSelector).ClearSelectionText = SPHttpUtility.HtmlEncode(SPResource.GetString("ContextSelectorClearSelection", new object[0]));
		ListSelector.SiteSelector = SiteSelector;
		ListSelector.WebSelector = WebSelector;
		((ContextSelector<SPList>)(object)ListSelector).ClearSelectionText = SPHttpUtility.HtmlEncode(SPResource.GetString("ContextSelectorClearSelection", new object[0]));
		if (!base.IsPostBack)
		{
			BtnOk.Text = SPResource.GetString("ExportUIStartExport", new object[0]);
			if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(base.Request, "Path")))
			{
				TxtBackupPath.Text = SPRequestParameterUtility.GetValue<string>(base.Request, "Path");
			}
			if (SPRequestParameterUtility.QueryStringEquals(base.Request, "Overwrite", "1", StringComparison.OrdinalIgnoreCase))
			{
				CBOverwrite.Checked = true;
			}
			if (SPRequestParameterUtility.QueryStringEquals(base.Request, "IncludeSecurity", "1", StringComparison.OrdinalIgnoreCase))
			{
				CBSecurity.Checked = true;
			}
			((WebControl)(object)WebSelector).Enabled = false;
			((WebControl)(object)ListSelector).Enabled = false;
			DdlExportVersions.Items.Add(new ListItem(SPResource.GetString("ExportVersionOptionAllVersions", new object[0]), "All"));
			DdlExportVersions.Items.Add(new ListItem(SPResource.GetString("ExportVersionOptionLastMajor", new object[0]), "LastMajor"));
			DdlExportVersions.Items.Add(new ListItem(SPResource.GetString("ExportVersionOptionCurrent", new object[0]), "CurrentVersion"));
			DdlExportVersions.Items.Add(new ListItem(SPResource.GetString("ExportVersionOptionLastMajorMinor", new object[0]), "LastMajorAndMinor"));
			if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(base.Request, "ExportVersions")))
			{
				switch (SPRequestParameterUtility.GetValue<string>(base.Request, "ExportVersions"))
				{
				case "0":
					DdlExportVersions.SelectedIndex = 0;
					break;
				case "1":
					DdlExportVersions.SelectedIndex = 1;
					break;
				case "2":
					DdlExportVersions.SelectedIndex = 2;
					break;
				case "3":
					DdlExportVersions.SelectedIndex = 3;
					break;
				}
			}
		}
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
	}
}
