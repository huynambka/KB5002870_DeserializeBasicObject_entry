using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal static class SearchUrlHandler
{
	public static string BuildSearchUrlWithKeyword(string keyword)
	{
		string text = BuildSearchCenterUrl();
		if (string.IsNullOrEmpty(text))
		{
			return BuildSearchResultsPageUrl() + "?k=" + SPHttpUtility.UrlKeyValueEncode(keyword);
		}
		return BuildSearchCenterResultsPageUrl(text) + "?k=" + SPHttpUtility.UrlKeyValueEncode(keyword);
	}

	public static string BuildPeopleSearchUrlWithKeyWord(string keyword)
	{
		string text = BuildSearchCenterUrl();
		if (string.IsNullOrEmpty(text))
		{
			return BuildSearchResultsPageUrl() + "?k=" + SPHttpUtility.UrlKeyValueEncode(keyword) + "&s=People";
		}
		return BuildPeopleSearchResultPageUrl(text) + "?k=" + SPHttpUtility.UrlKeyValueEncode(keyword);
	}

	private static string BuildSearchResultsPageUrl()
	{
		string firstPart = string.Empty;
		if (SPContext.Current != null)
		{
			firstPart = SPContext.Current.Web.Url;
		}
		return StringUtils.ConcatUrls(firstPart, "/_layouts/OSSSearchResults.aspx");
	}

	private static string BuildSearchCenterResultsPageUrl(string searchCenterUrl)
	{
		return StringUtils.ConcatUrls(searchCenterUrl, "Results.aspx");
	}

	private static string BuildPeopleSearchResultPageUrl(string searchCenterUrl)
	{
		return StringUtils.ConcatUrls(searchCenterUrl, "PeopleResults.aspx");
	}

	private static string BuildSearchCenterUrl()
	{
		return SearchCommon.GetSearchCenterUrl();
	}
}
