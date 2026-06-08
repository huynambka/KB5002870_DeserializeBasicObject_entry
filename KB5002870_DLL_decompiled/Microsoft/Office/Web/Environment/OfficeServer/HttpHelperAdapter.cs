using System;
using System.Web;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Web.Environment.OfficeServer;

public class HttpHelperAdapter : HttpHelperAdapterBase
{
	public override Uri GetCurrentBrowserPageUri(HttpContextBase currentHttpContext)
	{
		return new Uri(SPAlternateUrl.ContextUri.AbsoluteUri);
	}

	public override bool IsRequestSsl(HttpRequestBase httpRequest)
	{
		return httpRequest.Url.Scheme == Uri.UriSchemeHttps;
	}

	public override bool IsUrlClusterSpecified(Uri uri)
	{
		return true;
	}

	public override string UpdateHostWithCluster(string host, string cluster)
	{
		return host;
	}

	public override string UpdateHostWithDogfood(string host, bool sendToDogfood)
	{
		return host;
	}
}
