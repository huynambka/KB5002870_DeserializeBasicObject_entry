using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class SiteDirectoryRuntime
{
	public SiteDirectoryRuntime(CategoryResultsWebPart wp)
	{
	}

	public string EnsureIsAllowedProtocol(string urlToCheck)
	{
		if (urlToCheck != null && urlToCheck.Length > 0 && SPUrlUtility.IsProtocolAllowed(urlToCheck))
		{
			return urlToCheck;
		}
		return string.Empty;
	}
}
