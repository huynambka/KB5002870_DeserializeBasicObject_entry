using System;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class UnattachedDbSelectPage : OperationsPage
{
	internal const string SessionName = "UnattachedContentDatabase";

	protected SPContentDatabase m_Database;

	protected ContentDatabaseSection ContentDatabaseSection;

	protected Button BtnNext;

	protected RadioButton RbSiteBackup;

	protected RadioButton RbExport;

	protected RadioButton RbViewContent;

	public SPContentDatabase UnattachedDatabase
	{
		get
		{
			if ((SPPersistedObject)(object)m_Database == (SPPersistedObject)null)
			{
				m_Database = SPContentDatabase.CreateUnattachedContentDatabase(ContentDatabaseSection.DatabaseServer, ContentDatabaseSection.DatabaseName, ContentDatabaseSection.DatabaseUserName, ContentDatabaseSection.DatabasePassword);
			}
			return m_Database;
		}
		set
		{
			m_Database = value;
		}
	}

	internal static SPContentDatabase UnattachedContentDatabase
	{
		get
		{
			object obj = HttpContext.Current.Session["UnattachedContentDatabase"];
			return (SPContentDatabase)((obj is SPContentDatabase) ? obj : null);
		}
	}

	internal static bool UseContentDatabase(HttpRequest request)
	{
		string text = request["UseContentDatabase"];
		if (!string.IsNullOrEmpty(text))
		{
			return text == "1";
		}
		return false;
	}

	internal static SPContentDatabase GetContentDatabase(HttpRequest request, Guid siteId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		SPContentDatabase val = null;
		if (UseContentDatabase(request))
		{
			val = UnattachedContentDatabase;
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				throw new SPException(SPResource.GetString("UnattachedDBNotFound", new object[0]));
			}
		}
		else
		{
			SPSite val2 = new SPSite(siteId);
			try
			{
				val = val2.ContentDatabase;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		return val;
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		base.OnLoad(e);
		if (ContentDatabaseSection != null)
		{
			ContentDatabaseSection.Description = SPResource.GetString("UnattachedDBSelectPageDescription", new object[0]);
		}
		SPContentDatabase val = (SPContentDatabase)Page.Session["UnattachedContentDatabase"];
		if (!Page.IsPostBack && (SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			ContentDatabaseSection.DatabaseName = ((SPPersistedObject)val).Name;
			ContentDatabaseSection.DatabaseServer = ((SPDatabase)val).ConnectionString.DataSource;
			if (!string.IsNullOrEmpty(((SPDatabase)val).Username))
			{
				ContentDatabaseSection.DatabaseUserName = ((SPDatabase)val).Username;
			}
		}
		if (!base.IsPostBack)
		{
			BtnNext.Text = SPResource.GetString("BackupUINext", new object[0]);
			RbSiteBackup.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("SiteCollectionBackup", new object[0]));
			RbExport.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("SiteOrListExport", new object[0]));
			RbViewContent.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("UnattachedViewContent", new object[0]));
			if (SPRequestParameterUtility.QueryStringEquals(base.Request, "IsSiteBackup", "1", StringComparison.OrdinalIgnoreCase))
			{
				RbExport.Checked = false;
				RbSiteBackup.Checked = true;
			}
			else if (SPRequestParameterUtility.QueryStringEquals(base.Request, "IsExport", "1", StringComparison.OrdinalIgnoreCase))
			{
				RbExport.Checked = true;
				RbSiteBackup.Checked = false;
			}
		}
	}

	protected void Next_Click(object sender, EventArgs e)
	{
		if (Page.IsValid)
		{
			m_Database = null;
			Page.Session.Add("UnattachedContentDatabase", UnattachedDatabase);
			string text = null;
			if (RbSiteBackup.Checked)
			{
				text = "SiteCollectionBackup.aspx?IsUnattached=1";
			}
			else if (RbExport.Checked)
			{
				text = "SiteAndListExport.aspx?IsUnattached=1";
			}
			else if (RbViewContent.Checked)
			{
				text = "UnattachedDbBrowse.aspx";
			}
			SPUtility.Redirect(text, (SPRedirectFlags)17, Context);
		}
	}
}
