using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class QuerySuggestionsImport : SearchObjectAdminPageBase, IQuerySuggestionImport
{
	protected HtmlInputFile importFile;

	protected CustomValidator querySuggestionImportFileValidator;

	protected Literal pageHeader;

	protected Literal pageTitle;

	protected Literal importFileLabel;

	protected Button btnOk;

	protected Button btnCancel;

	private QuerySuggestionsImportHelper helper;

	HtmlInputFile IQuerySuggestionImport.ImportFile => importFile;

	CustomValidator IQuerySuggestionImport.QuerySuggestionImportFileValidator => querySuggestionImportFileValidator;

	Literal IQuerySuggestionImport.PageHeader => pageHeader;

	Literal IQuerySuggestionImport.PageTitle => pageTitle;

	Literal IQuerySuggestionImport.ImportFileLabel => importFileLabel;

	HttpRequest IQuerySuggestionImport.Request => ((Control)(object)this).Page.Request;

	Button IQuerySuggestionImport.BtnOk => btnOk;

	Button IQuerySuggestionImport.BtnCancel => btnCancel;

	string IQuerySuggestionImport.PageLevelParam => base.PageLevelParam;

	SearchObjectLevel IQuerySuggestionImport.PageLevel
	{
		get
		{
			if (!_PageLevel.HasValue)
			{
				return SearchObjectLevel.SPSiteSubscription;
			}
			return _PageLevel.Value;
		}
	}

	string IQuerySuggestionImport.FormatPageUrl(string url)
	{
		return url;
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		RankingManager ranking = new RemoteRanking((SearchServiceApplicationProxy)_SearchApplication, _PageOwner, RankingFilter.Administration);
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
