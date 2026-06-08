using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI.Central;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class QuerySuggestionsImport : SearchApplicationAdminPageBase, IQuerySuggestionImport
{
	protected HtmlInputFile importFile;

	protected CustomValidator querySuggestionImportFileValidator;

	protected Literal pageHeader;

	protected Literal pageTitle;

	protected Literal importFileLabel;

	protected Button btnOk;

	protected Button btnCancel;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	private QuerySuggestionsImportHelper helper;

	private RankingManager ranking;

	HtmlInputFile IQuerySuggestionImport.ImportFile => importFile;

	CustomValidator IQuerySuggestionImport.QuerySuggestionImportFileValidator => querySuggestionImportFileValidator;

	Literal IQuerySuggestionImport.PageHeader => pageHeader;

	Literal IQuerySuggestionImport.PageTitle => pageTitle;

	Literal IQuerySuggestionImport.ImportFileLabel => importFileLabel;

	HttpRequest IQuerySuggestionImport.Request => ((Control)(object)this).Page.Request;

	Button IQuerySuggestionImport.BtnOk => btnOk;

	Button IQuerySuggestionImport.BtnCancel => btnCancel;

	string IQuerySuggestionImport.PageLevelParam => string.Empty;

	SearchObjectLevel IQuerySuggestionImport.PageLevel => SearchObjectLevel.Ssa;

	string IQuerySuggestionImport.FormatPageUrl(string url)
	{
		return FormatPageUrlWithSSAId(url);
	}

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
		ranking = new Ranking(GetCurrentSearchApplication(cached: false), RankingFilter.Administration, new SearchObjectOwner(Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty));
		helper = new QuerySuggestionsImportHelper(ranking, this);
		helper.LoadSettings();
	}

	protected void btnOk_Click(object sender, EventArgs args)
	{
		helper.ImportFile();
	}

	protected void btnCancel_Click(object sender, EventArgs e)
	{
		helper.Redirect();
	}
}
