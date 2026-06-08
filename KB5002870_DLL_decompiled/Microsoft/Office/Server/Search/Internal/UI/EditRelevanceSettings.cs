using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditRelevanceSettings : SearchObjectAdminPageBase, IEditRelevanceSettings
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected InputFormTextBox level1Pages;

	protected InputFormCustomValidator level1PagesError;

	protected InputFormTextBox level2Pages;

	protected InputFormCustomValidator level2PagesError;

	protected InputFormTextBox level3Pages;

	protected InputFormCustomValidator level3PagesError;

	protected InputFormTextBox demotedSites;

	protected InputFormCustomValidator demotedSitesError;

	protected InputFormCheckBox refreshNow;

	protected InputFormCustomValidator refreshNowError;

	protected InputFormLabel analyticsStatus;

	private EditRelevanceSettingsHelper helper;

	Literal IEditRelevanceSettings.PageTitle => pageTitle;

	Literal IEditRelevanceSettings.PageHeader => pageHeader;

	InputFormTextBox IEditRelevanceSettings.Level1Pages => level1Pages;

	InputFormCustomValidator IEditRelevanceSettings.Level1PagesError => level1PagesError;

	InputFormTextBox IEditRelevanceSettings.Level2Pages => level2Pages;

	InputFormCustomValidator IEditRelevanceSettings.Level2PagesError => level2PagesError;

	InputFormTextBox IEditRelevanceSettings.Level3Pages => level3Pages;

	InputFormCustomValidator IEditRelevanceSettings.Level3PagesError => level3PagesError;

	InputFormTextBox IEditRelevanceSettings.DemotedSites => demotedSites;

	InputFormCustomValidator IEditRelevanceSettings.DemotedSitesError => demotedSitesError;

	InputFormCheckBox IEditRelevanceSettings.RefreshNow => refreshNow;

	InputFormCustomValidator IEditRelevanceSettings.RefreshNowError => refreshNowError;

	InputFormLabel IEditRelevanceSettings.AnalyticsStatus => analyticsStatus;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)_SearchApplication;
		RankingManager ranking = new RemoteRanking(searchServiceApplicationProxy, _PageOwner, RankingFilter.Administration);
		helper = new EditRelevanceSettingsHelper(ranking, this, ((SPPersistedObject)searchServiceApplicationProxy).Name, fCentralAdmin: false);
		((Control)(object)refreshNow).Visible = false;
		((CheckBox)(object)refreshNow).Checked = false;
		((Control)(object)analyticsStatus).Visible = false;
		if (!((Page)(object)this).IsPostBack)
		{
			helper.LoadSettings();
		}
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsValid && helper.SaveSettings())
		{
			Redirect("searchadmin/TA_searchadministration.aspx");
		}
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		Redirect("searchadmin/TA_searchadministration.aspx");
	}

	public void Redirect(string url)
	{
		SPUtility.Redirect(url, (SPRedirectFlags)5, HttpContext.Current);
	}
}
