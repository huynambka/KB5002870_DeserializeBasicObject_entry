using System;
using System.Collections.Specialized;
using System.Net;
using System.Web;

namespace Microsoft.AnalysisServices.Streaming.Azure;

public sealed class GlobalService
{
	private const string c_clusterCacheName = "ClusterNamesCache";

	private const int c_clusterCacheItemExpireDurationInMinutes = 5;

	private static readonly UriTemplate c_resolveClusterForTennatUriTemplate = new UriTemplate("Tenants/{tenantId}/EndpointType/{endpointType}/ClusterUris/?secondaryKey={secondaryKey}");

	private Uri globalServiceEndpoint;

	private RestClient restClient;

	private static readonly IInMemoryCache<ClusterAssignmentRecord> clusterNameCache = new InMemoryCache<ClusterAssignmentRecord>("ClusterNamesCache", new NameValueCollection());

	public GlobalService(Uri clusterUri)
	{
		string clientCertificateThumbprint = ServerPool.ClientCertificateThumbprint;
		globalServiceEndpoint = ClusterMapper.GetEndpoint(clusterUri, ClusterEndpoint.GlobalService);
		restClient = new RestClient(clientCertificateThumbprint);
	}

	public ClusterAssignmentRecord ResolveClusterFortenant(string tenantID, string secondaryKey, ClusterEndpoint endpoint)
	{
		Uri resolveClusterFortenantUri = c_resolveClusterForTennatUriTemplate.BindByName(globalServiceEndpoint, new NameValueCollection
		{
			{
				"tenantID",
				HttpUtility.UrlEncode(tenantID)
			},
			{
				"secondaryKey",
				HttpUtility.UrlEncode(secondaryKey)
			},
			{
				"endpointType",
				HttpUtility.UrlEncode(endpoint.ToString())
			}
		});
		Func<Uri, ClusterAssignmentRecord> func = delegate(Uri uri)
		{
			HttpWebRequest request = restClient.CreateGetRequest(uri);
			return AzureHttpUtility.GetResponse<ClusterAssignmentRecord>(request);
		};
		return clusterNameCache.AddOrGetExisting(tenantID + secondaryKey + endpoint, () => restClient.HandleRequest(func, resolveClusterFortenantUri, "Failed to resolve cluster for tenant", ignoreBadRequest: false), TimeSpan.FromMinutes(5.0));
	}
}
