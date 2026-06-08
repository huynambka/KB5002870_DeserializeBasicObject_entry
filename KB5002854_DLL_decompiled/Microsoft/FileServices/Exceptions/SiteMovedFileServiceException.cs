using System;
using System.Collections.Specialized;
using System.Net;
using System.Web;

namespace Microsoft.FileServices.Exceptions;

internal class SiteMovedFileServiceException : ItemNotFoundFileServiceException
{
	public const string MessageText = "The site has been moved to a new location.";

	protected override string DefaultMessage => "The site has been moved to a new location.";

	protected override HttpStatusCode StatusCode => (HttpStatusCode)308;

	public Uri NewSiteUri { get; private set; }

	public Uri RedirectUri { get; private set; }

	public SiteMovedFileServiceException(Uri newSiteUri, Uri redirectUri, string message = "The site has been moved to a new location.")
		: base(null, exposeMessageToClient: true, isExpected: true, null, message)
	{
		NewSiteUri = newSiteUri;
		RedirectUri = redirectUri;
		base.ErrorInformation.ErrorValue = redirectUri.AbsoluteUri;
		base.ErrorInformation.HttpStatusDescriptionOverride = "Permanent Redirect";
		NameValueCollection headers = HttpContext.Current.Request.Headers;
		string text = headers["X-AGS-RouteKey"];
		if (text != null)
		{
			AddHeader("X-AGSRESP-TransparentRedirect", "true");
			AddHeader("X-AGSRESP-RouteKey", text);
			AddHeader("X-AGSRESP-RouteKeyApplicationEndpointList", newSiteUri.Host);
		}
	}
}
