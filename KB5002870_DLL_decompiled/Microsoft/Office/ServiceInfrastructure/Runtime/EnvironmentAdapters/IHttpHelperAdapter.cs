using System;
using System.Web;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IHttpHelperAdapter
{
	string GetStaticContentHost(string host, string sharedHostNameOverrideSetting);

	string UpdateHostWithCluster(string host, string cluster);

	bool IsUrlClusterSpecified(Uri uri);

	bool IsUrlClusterSpecified(Uri uri, string cluster);

	string GetUrlCluster(Uri uri);

	bool IsClusterRedirectionEnabled(string cluster);

	string UpdateHostWithDogfood(string host, bool sendToDogfood);

	bool IsRequestSsl(HttpRequestBase httpRequest);

	Uri GetCurrentBrowserPageUri(HttpContextBase currentHttpContext);

	string GetDefaultIisApplicationRoot();

	Uri GetCurrentRoleInstanceEndpointUri(string endpoint);
}
