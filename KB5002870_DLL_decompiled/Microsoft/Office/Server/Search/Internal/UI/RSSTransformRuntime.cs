using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal class RSSTransformRuntime
{
	public const string RuntimeNamespace = "http://schemas.microsoft.com/WebParts/v3/srchrss/runtime";

	public static string EnsureIsAllowedProtocol(string urlToCheck)
	{
		string result = string.Empty;
		if (urlToCheck != null && urlToCheck.Length > 0 && SPUrlUtility.IsProtocolAllowed(urlToCheck))
		{
			result = urlToCheck;
		}
		return result;
	}
}
