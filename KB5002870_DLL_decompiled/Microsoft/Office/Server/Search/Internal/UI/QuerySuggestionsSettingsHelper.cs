using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal class QuerySuggestionsSettingsHelper : SearchApplicationAdminPageBase
{
	internal const string InternalNameAlwaysSuggestTypeName = "alwayssuggest";

	internal const string InternalNameBlockListTypeName = "blocklist";

	internal const string InternalNameQueryParameterType = "type";

	internal const string InternalNameQueryParameterLanguage = "lang";

	private RankingManager ranking;

	private IQuerySuggestionsSettings page;

	public QuerySuggestionsSettingsHelper(IQuerySuggestionsSettings page, RankingManager ranking)
	{
		this.page = page;
		this.ranking = ranking;
	}

	internal static Guid GetTenantIdFromContext()
	{
		if (SPContext.Current == null || SPContext.Current.SiteSubscription == null || !(SPContext.Current.SiteSubscription.Id != (SPSiteSubscriptionIdentifier)null))
		{
			return SearchObjectOwner.DefaultTenantId;
		}
		return SPContext.Current.SiteSubscription.Id.Id;
	}

	internal void LoadSettings()
	{
		((CheckBox)(object)page.CheckBoxQuerySuggest).Checked = ranking.QuerySuggestionsEnabled;
		int[] queryLanguages = SearchAdminUtils.QueryLanguages;
		for (int i = 0; i < queryLanguages.Length; i++)
		{
			int num = queryLanguages[i];
			string queryLanguageDisplayName = SearchAdminUtils.GetQueryLanguageDisplayName(num);
			List<ListItem> list = new List<ListItem>();
			if (!string.IsNullOrEmpty(queryLanguageDisplayName))
			{
				ListItem listItem = new ListItem();
				listItem.Text = queryLanguageDisplayName;
				listItem.Value = num.ToString(CultureInfo.InvariantCulture);
				if (num == CultureInfo.CurrentCulture.LCID)
				{
					listItem.Selected = true;
				}
				list.Add(listItem);
			}
			list.Sort((ListItem x, ListItem y) => string.Compare(x.Text, y.Text, CultureInfo.CurrentUICulture, CompareOptions.IgnoreCase));
			foreach (ListItem item in list)
			{
				page.Language.Items.Add(item);
			}
		}
		SetImportExportLinks(CultureInfo.CurrentCulture);
		page.BtnCancel.Attributes["Title"] = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.SearchConfigWizard_Cancel_Button_Text));
		page.BtnSave.Attributes["Title"] = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.QuerySuggestionSettings_SaveButton_Text));
		((Control)(object)page.CheckBoxQuerySuggest).Focus();
	}

	internal void Save()
	{
		ranking.QuerySuggestionsEnabled = ((CheckBox)(object)page.CheckBoxQuerySuggest).Checked;
	}

	internal void ChangeLanguage()
	{
		CultureInfo importExportLinks = new CultureInfo(int.Parse(page.Language.Items[page.Language.SelectedIndex].Value, CultureInfo.InvariantCulture.NumberFormat));
		SetImportExportLinks(importExportLinks);
	}

	private void SetImportExportLinks(CultureInfo culture)
	{
		string text = string.Empty;
		if (page.PageLevelParam.Length > 0)
		{
			text = "&" + page.PageLevelParam;
		}
		page.ImportAlwaysSuggestPhrases.NavigateUrl = page.FormatPageUrl("querysuggestionsimport.aspx", SPHttpUtility.UrlKeyValueEncode("type") + "=" + SPHttpUtility.UrlKeyValueEncode("alwayssuggest") + "&" + SPHttpUtility.UrlKeyValueEncode("lang") + "=" + SPHttpUtility.UrlKeyValueEncode(culture.Name) + text);
		page.ImportBlockListPhrases.NavigateUrl = page.FormatPageUrl("querysuggestionsimport.aspx", SPHttpUtility.UrlKeyValueEncode("type") + "=" + SPHttpUtility.UrlKeyValueEncode("blocklist") + "&" + SPHttpUtility.UrlKeyValueEncode("lang") + "=" + SPHttpUtility.UrlKeyValueEncode(culture.Name) + text);
		page.ExportAlwaysSuggestPhrases.NavigateUrl = page.FormatPageUrl("querysuggestionsexport.aspx", SPHttpUtility.UrlKeyValueEncode("type") + "=" + SPHttpUtility.UrlKeyValueEncode("alwayssuggest") + "&" + SPHttpUtility.UrlKeyValueEncode("lang") + "=" + SPHttpUtility.UrlKeyValueEncode(culture.Name) + text);
		page.ExportBlockListPhrases.NavigateUrl = page.FormatPageUrl("querysuggestionsexport.aspx", SPHttpUtility.UrlKeyValueEncode("type") + "=" + SPHttpUtility.UrlKeyValueEncode("blocklist") + "&" + SPHttpUtility.UrlKeyValueEncode("lang") + "=" + SPHttpUtility.UrlKeyValueEncode(culture.Name) + text);
	}
}
