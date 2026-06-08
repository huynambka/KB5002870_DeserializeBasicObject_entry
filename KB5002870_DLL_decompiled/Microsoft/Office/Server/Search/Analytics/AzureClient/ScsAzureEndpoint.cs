using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Office.Server.Search.Analytics.AzureClient;

public class ScsAzureEndpoint
{
	public static string CreateAnalyticsEndpoint(string endpoint)
	{
		if (endpoint == null)
		{
			throw new ParseScsAzureEndpointException("Scs endpoint uri is null");
		}
		if (string.IsNullOrWhiteSpace(endpoint))
		{
			throw new ParseScsAzureEndpointException("Scs endpoint uri is empty");
		}
		if (!endpoint.Contains("backend"))
		{
			ULS.SendTraceTag(23962968u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "Assuming test endpoint {0}", new object[1] { endpoint });
			return endpoint;
		}
		return endpoint.Replace("backend", "analytics");
	}
}
