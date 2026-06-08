using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI.Central;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class QuerySuggestionsSettings : SearchApplicationAdminPageBase, IQuerySuggestionsSettings
{
	internal const string InternalNameAlwaysSuggestTypeName = "alwayssuggest";

	internal const string InternalNameBlockListTypeName = "blocklist";

	protected InputFormCheckBox checkBoxQuerySuggest;

	protected DropDownList language;

	protected HyperLink importAlwaysSuggestPhrases;

	protected HyperLink exportAlwaysSuggestPhrases;

	protected HyperLink importBlockListPhrases;

	protected HyperLink exportBlockListPhrases;

	protected Button btnSave;

	protected Button btnCancel;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	private QuerySuggestionsSettingsHelper helper;

	private RankingManager ranking;

	InputFormCheckBox IQuerySuggestionsSettings.CheckBoxQuerySuggest => checkBoxQuerySuggest;

	DropDownList IQuerySuggestionsSettings.Language => language;

	HyperLink IQuerySuggestionsSettings.ImportAlwaysSuggestPhrases => importAlwaysSuggestPhrases;

	HyperLink IQuerySuggestionsSettings.ExportAlwaysSuggestPhrases => exportAlwaysSuggestPhrases;

	HyperLink IQuerySuggestionsSettings.ImportBlockListPhrases => importBlockListPhrases;

	HyperLink IQuerySuggestionsSettings.ExportBlockListPhrases => exportBlockListPhrases;

	Button IQuerySuggestionsSettings.BtnCancel => btnCancel;

	Button IQuerySuggestionsSettings.BtnSave => btnSave;

	string IQuerySuggestionsSettings.PageLevelParam => string.Empty;

	string IQuerySuggestionsSettings.FormatPageUrl(string urlPath, string urlParameters)
	{
		return FormatPageUrlWithSSAId(urlPath) + "&" + urlParameters;
	}

	protected override void OnLoad(EventArgs e)
	{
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
		if (((Control)(object)this).Page.IsPostBack)
		{
			SPUtility.ValidateFormDigest();
		}
		DataVerification.ThrowIfNull(checkBoxQuerySuggest, "checkBoxQuerySuggest");
		DataVerification.ThrowIfNull(importAlwaysSuggestPhrases, "importAlwaysSuggestPhrases");
		DataVerification.ThrowIfNull(exportAlwaysSuggestPhrases, "exportAlwaysSuggestPhrases");
		DataVerification.ThrowIfNull(importBlockListPhrases, "importBlockListPhrases");
		DataVerification.ThrowIfNull(exportBlockListPhrases, "exportBlockListPhrases");
		SearchServiceApplication searchApplication = GetCurrentSearchApplication(cached: false);
		ranking = new Ranking(searchApplication, RankingFilter.Administration, new SearchObjectOwner(Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty));
		helper = new QuerySuggestionsSettingsHelper(this, ranking);
		if (!((Page)(object)this).IsPostBack)
		{
			helper.LoadSettings();
		}
		base.OnLoad(e);
	}

	protected void btnSave_Click(object sender, EventArgs e)
	{
		helper.Save();
		Redirect();
	}

	protected void btnCancel_Click(object sender, EventArgs e)
	{
		Redirect();
	}

	protected void Language_SelectedIndexChanged(object sender, EventArgs e)
	{
		helper.ChangeLanguage();
		((Control)(object)this).Page.SetFocus(language);
	}

	private void Redirect()
	{
		SPUtility.Redirect(FormatPageUrlWithSSAId("/searchadministration.aspx"), (SPRedirectFlags)1, HttpContext.Current);
	}
}
