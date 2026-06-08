using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing;

internal class SPSharingLinkRedirectInfo
{
	internal SPSharingLinkRedirectTarget Target { get; set; }

	internal string UrlWithoutQueryString { get; set; }

	internal string QueryString { get; set; }

	internal SPRedirectFlags RedirectFlags { get; set; }

	internal SPSharingLinkRedirectInfo()
	{
	}
}
