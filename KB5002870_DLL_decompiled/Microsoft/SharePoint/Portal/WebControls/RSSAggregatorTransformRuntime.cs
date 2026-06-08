using Microsoft.Office.Server.Infrastructure;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class RSSAggregatorTransformRuntime
{
	public const string RuntimeNamespace = "http://schemas.microsoft.com/WebParts/v3/rssagg/runtime";

	public static string MakeSafe(string unsafeHtml)
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(unsafeHtml))
		{
			result = SafeHtmlWrapper.MakeSafe(unsafeHtml);
		}
		return result;
	}
}
