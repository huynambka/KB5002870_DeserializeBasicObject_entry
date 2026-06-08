using System;
using System.Net;

namespace Microsoft.SharePoint.Deployment;

internal class RestApiClientWebRequestEventArgs : EventArgs
{
	public WebRequest WebRequest { get; set; }

	public RestApiClientWebRequestEventArgs(WebRequest webRequest)
	{
		if (webRequest == null)
		{
			throw new ArgumentNullException("webRequest");
		}
		WebRequest = webRequest;
	}
}
