using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Streaming.Azure;

public static class ClusterMapper
{
	private static readonly Dictionary<ClusterEndpoint, string> s_endpointPathMapping = new Dictionary<ClusterEndpoint, string>
	{
		{
			ClusterEndpoint.Root,
			string.Empty
		},
		{
			ClusterEndpoint.Management,
			"mgmt"
		},
		{
			ClusterEndpoint.GlobalService,
			"globalservice"
		},
		{
			ClusterEndpoint.SharepointIntegrationService,
			"sharepoint"
		}
	};

	public static Uri DefaultClusterRoot => GetEndpoint(new Uri(ServerPool.ManagementEndpoint), ClusterEndpoint.Root);

	public static Uri GetFixedClusterForTenant(string tenantId, string secondaryKey, ClusterEndpoint endpoint)
	{
		ClusterAssignmentRecord clusterAssignmentRecord = ResolveInGlobalService(tenantId, secondaryKey, endpoint);
		Uri uri = null;
		if (clusterAssignmentRecord != null)
		{
			uri = clusterAssignmentRecord.FixedClusterUri;
		}
		ServerPool.Diagnostics.LogInformation("GetFixedClusterForTennat (tenantId={0}, SecondaryKey={1}, endpoint={2}) resolved to [{3}]", tenantId, secondaryKey, endpoint.ToString(), uri);
		return uri;
	}

	public static Uri GetDynamicClusterForTenant(string tenantId, string secondaryKey, ClusterEndpoint endpoint)
	{
		ClusterAssignmentRecord clusterAssignmentRecord = ResolveInGlobalService(tenantId, secondaryKey, endpoint);
		Uri uri = null;
		uri = ((clusterAssignmentRecord != null && !(clusterAssignmentRecord.DynamicClusterUri == null)) ? clusterAssignmentRecord.DynamicClusterUri : DefaultClusterRoot);
		ServerPool.Diagnostics.LogInformation("GetDynamicClusterForTennat (tenantId={0}, SecondaryKey={1}, endpoint={2}) resolved to [{3}]", tenantId, secondaryKey, endpoint.ToString(), uri);
		return uri;
	}

	public static Uri GetEndpoint(Uri anyClusterUri, ClusterEndpoint targetEndpoint)
	{
		UriBuilder uriBuilder = new UriBuilder(anyClusterUri);
		uriBuilder.Path = s_endpointPathMapping[targetEndpoint];
		uriBuilder.Query = string.Empty;
		return uriBuilder.Uri;
	}

	private static ClusterAssignmentRecord ResolveInGlobalService(string tenantId, string secondaryKey, ClusterEndpoint endpoint)
	{
		ServerPool.Diagnostics.LogInformationWithoutPII("Default cluster root host is set to {0}", DefaultClusterRoot.Host);
		GlobalService globalService = new GlobalService(DefaultClusterRoot);
		ServerPool.Diagnostics.LogInformation("Start ResolveInGlobalService(tenantId={0}, SecondaryKey={1}, endpoint={2})", tenantId, secondaryKey, endpoint.ToString());
		ClusterAssignmentRecord clusterAssignmentRecord = globalService.ResolveClusterFortenant(tenantId, secondaryKey, endpoint);
		ServerPool.Diagnostics.LogInformation("ResolveInGlobalService (tenantId={0}, SecondaryKey={1}, endpoint={2}), Global service returned [{3}]", tenantId, secondaryKey, endpoint.ToString(), clusterAssignmentRecord);
		return clusterAssignmentRecord;
	}
}
