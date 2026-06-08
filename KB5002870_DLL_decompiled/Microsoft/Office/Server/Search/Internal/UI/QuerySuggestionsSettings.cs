using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class QuerySuggestionsSettings : SearchObjectAdminPageBase, IQuerySuggestionsSettings
{
	protected InputFormCheckBox checkBoxQuerySuggest;

	protected DropDownList language;

	protected HyperLink importAlwaysSuggestPhrases;

	protected HyperLink exportAlwaysSuggestPhrases;

	protected HyperLink importBlockListPhrases;

	protected HyperLink exportBlockListPhrases;

	protected Button btnSave;

	protected Button btnCancel;

	private QuerySuggestionsSettingsHelper helper;

	InputFormCheckBox IQuerySuggestionsSettings.CheckBoxQuerySuggest => checkBoxQuerySuggest;

	DropDownList IQuerySuggestionsSettings.Language => language;

	HyperLink IQuerySuggestionsSettings.ImportAlwaysSuggestPhrases => importAlwaysSuggestPhrases;

	HyperLink IQuerySuggestionsSettings.ExportAlwaysSuggestPhrases => exportAlwaysSuggestPhrases;

	HyperLink IQuerySuggestionsSettings.ImportBlockListPhrases => importBlockListPhrases;

	HyperLink IQuerySuggestionsSettings.ExportBlockListPhrases => exportBlockListPhrases;

	Button IQuerySuggestionsSettings.BtnCancel => btnCancel;

	Button IQuerySuggestionsSettings.BtnSave => btnSave;

	string IQuerySuggestionsSettings.PageLevelParam => base.PageLevelParam;

	string IQuerySuggestionsSettings.FormatPageUrl(string urlPath, string urlParameters)
	{
		return urlPath + "?" + urlParameters;
	}

	protected override void OnLoad(EventArgs e)
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			SPUtility.ValidateFormDigest();
		}
		DataVerification.ThrowIfNull(checkBoxQuerySuggest, "CheckBoxQuerySuggest");
		DataVerification.ThrowIfNull(importAlwaysSuggestPhrases, "importAlwaysSuggestPhrases");
		DataVerification.ThrowIfNull(exportAlwaysSuggestPhrases, "exportAlwaysSuggestPhrases");
		DataVerification.ThrowIfNull(importBlockListPhrases, "importBlockListPhrases");
		DataVerification.ThrowIfNull(exportBlockListPhrases, "exportBlockListPhrases");
		RankingManager ranking = new RemoteRanking((SearchServiceApplicationProxy)_SearchApplication, _PageOwner, RankingFilter.Administration);
		helper = new QuerySuggestionsSettingsHelper(this, ranking);
		if (!((Page)(object)this).IsPostBack)
		{
			helper.LoadSettings();
		}
		((LayoutsPageBase)this).OnLoad(e);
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
		SPUtility.Redirect("searchadmin/TA_searchadministration.aspx", (SPRedirectFlags)5, HttpContext.Current);
	}
}
