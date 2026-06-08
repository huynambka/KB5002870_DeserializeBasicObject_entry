using System;
using System.Web;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class HttpHelperAdapterBase : IHttpHelperAdapter
{
	public virtual string GetStaticContentHost(string host, string sharedHostNameOverrideSetting)
	{
		return host;
	}

	public virtual string UpdateHostWithCluster(string host, string cluster)
	{
		return host;
	}

	public virtual bool IsUrlClusterSpecified(Uri uri)
	{
		throw new NotImplementedException("This method is not implemented in this environment!");
	}

	public virtual bool IsUrlClusterSpecified(Uri uri, string cluster)
	{
		throw new NotImplementedException("This method is not implemented in this environment!");
	}

	public virtual string GetUrlCluster(Uri uri)
	{
		throw new NotImplementedException("This method is not implemented in this environment!");
	}

	public virtual bool IsClusterRedirectionEnabled(string cluster)
	{
		throw new NotImplementedException("This method is not implemented in this environment!");
	}

	public virtual string UpdateHostWithDogfood(string host, bool sendToDogfood)
	{
		throw new NotImplementedException("This method is not implemented in this environment!");
	}

	public virtual bool IsRequestSsl(HttpRequestBase httpRequest)
	{
		return httpRequest.Url.Scheme == Uri.UriSchemeHttps;
	}

	public virtual Uri GetCurrentBrowserPageUri(HttpContextBase currentHttpContext)
	{
		return currentHttpContext.Request.Url;
	}

	public virtual string GetDefaultIisApplicationRoot()
	{
		return Config.GetValue("ApplicationRoot", string.Empty);
	}

	public virtual Uri GetCurrentRoleInstanceEndpointUri(string endpoint)
	{
		throw new NotImplementedException("This method is not implemented in this environment!");
	}
}
