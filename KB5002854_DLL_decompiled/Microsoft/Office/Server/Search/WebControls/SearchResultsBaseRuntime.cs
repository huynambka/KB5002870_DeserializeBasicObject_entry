using System.Web;
using Microsoft.Office.Server.Infrastructure;

namespace Microsoft.Office.Server.Search.WebControls;

internal class SearchResultsBaseRuntime
{
	public const string RuntimeNamespace = "http://schemas.microsoft.com/WebParts/v3/searchresults/runtime";

	public static string MakeSafe(string unsafeHtml)
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(unsafeHtml))
		{
			result = SafeHtmlWrapper.MakeSafe(unsafeHtml);
		}
		return result;
	}

	public static string GetPlainTextFromHtml(string html)
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(html))
		{
			result = SafeHtmlWrapper.StripHtmlToPlainText(html);
			result = result.Replace("&nbsp;", " ").Replace("&NBSP;", " ");
		}
		return result;
	}

	public static string HtmlEncode(string text)
	{
		return HttpUtility.HtmlEncode(text);
	}

	public static string HtmlAttributeEncode(string text)
	{
		return HttpUtility.HtmlAttributeEncode(text);
	}
}
