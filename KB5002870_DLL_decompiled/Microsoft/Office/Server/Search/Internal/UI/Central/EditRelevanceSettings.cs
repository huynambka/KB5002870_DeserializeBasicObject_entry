using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI.Central;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditRelevanceSettings : SearchApplicationAdminPageBase, IEditRelevanceSettings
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

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	private EditRelevanceSettingsHelper helper;

	private RankingManager ranking;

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
		base.OnLoad(e);
		S2LeftNav_CentralAdmin.HRef = SearchAdminPageBase.CentralAdministrationUrl;
		S2LeftNav_Searchfarmdashboard.HRef = SearchAdminPageBase.CentralAdministrationUrl + "searchfarmdashboard.aspx";
		S2LeftNav_Dashboard.HRef = $"/searchadministration.aspx?appid={base.SearchApplicationId.ToString()}";
		Diagnostics.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Diagnostics", base.SearchApplicationId, base.IsReadOnlyMode);
		CrawlContent.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("CrawlContent", base.SearchApplicationId, base.IsReadOnlyMode);
		QueriesAndResults.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Queries", base.SearchApplicationId, base.IsReadOnlyMode);
		Diagnostics.DataBind();
		CrawlContent.DataBind();
		QueriesAndResults.DataBind();
		if (base.IsReadOnlyMode)
		{
			CrawlContent.HeaderTemplate = null;
			CrawlContent.FooterTemplate = null;
			QueriesAndResults.HeaderTemplate = null;
			QueriesAndResults.FooterTemplate = null;
		}
		S2LeftNav_Searchfarmdashboard_Item.Visible = !base.IsReadOnlyMode;
		SearchServiceApplication searchServiceApplication = GetCurrentSearchApplication(cached: false);
		ranking = new Ranking(searchServiceApplication, RankingFilter.Administration, new SearchObjectOwner(Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty));
		helper = new EditRelevanceSettingsHelper(ranking, this, ((SPPersistedObject)searchServiceApplication).Name, fCentralAdmin: true);
		if (!((Page)(object)this).IsPostBack)
		{
			helper.LoadSettings();
		}
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsValid && helper.SaveSettings())
		{
			Redirect();
		}
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		Redirect();
	}

	public void Redirect()
	{
		SPUtility.Redirect(FormatPageUrlWithSSAId("/searchadministration.aspx"), (SPRedirectFlags)1, HttpContext.Current);
	}
}
