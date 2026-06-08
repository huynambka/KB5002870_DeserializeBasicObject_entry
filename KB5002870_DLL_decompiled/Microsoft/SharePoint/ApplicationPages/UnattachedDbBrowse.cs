using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class UnattachedDbBrowse : SiteBackupExportPageBase
{
	protected SiteAdministrationSelector SiteSelector;

	protected WebAdministrationSelector WebSelector;

	protected ListAdministrationSelector ListSelector;

	private SPContentDatabase m_Database;

	protected Button BtnOk;

	protected RadioButton RbSiteBackup;

	protected RadioButton RbExport;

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
		if (Page.IsValid)
		{
			string text = null;
			if (RbSiteBackup.Checked)
			{
				text = "SiteCollectionBackup.aspx?IsUnattached=1";
			}
			else if (RbExport.Checked)
			{
				text = "SiteAndListExport.aspx?IsUnattached=1";
			}
			SPUtility.Redirect(text, (SPRedirectFlags)17, Context);
		}
	}

	protected void Previous_Click(object sender, EventArgs e)
	{
		if (Page.IsValid)
		{
			SPUtility.Redirect("UnattachedDbSelect.aspx?frombrowse=1", (SPRedirectFlags)17, Context);
		}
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
			RbSiteBackup.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("SiteCollectionBackup", new object[0]));
			RbExport.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("SiteOrListExport", new object[0]));
			BtnOk.Text = SPResource.GetString("BackupUINext", new object[0]);
			((WebControl)(object)WebSelector).Enabled = false;
			((WebControl)(object)ListSelector).Enabled = false;
		}
		if ((SPPersistedObject)(object)UnattachedDatabase == (SPPersistedObject)null)
		{
			SPUtility.Redirect("UnattachedDbSelect.aspx?error=nodb", (SPRedirectFlags)17, Context);
		}
		SiteSelector.UseContentDatabaseOnly = true;
		SiteSelector.ContentDatabase = UnattachedDatabase;
	}
}
