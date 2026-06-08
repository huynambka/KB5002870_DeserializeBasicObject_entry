using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class TenantShardSearchRoutingSelector : IRoutingSelector
{
	public RoutingConfig GetRoute(QueryProperties properties, VariantConfigurationSnapshot snapshot, SPContext context)
	{
		if (RoutingHelper.IsNotSupportedBy3SApi())
		{
			return new RoutingConfig(SearchOperationType.Local, SearchEvaluationMode.None, null);
		}
		if (RoutingHelper.IsSubstrateRoutedQuery(properties) || RoutingHelper.IsSubstrateEchoedQuery(properties))
		{
			return new RoutingConfig(SearchOperationType.Local, SearchEvaluationMode.None, null);
		}
		bool flag = RoutingHelper.IsMultiGeoQuery(properties, snapshot, context);
		if (IsTenantShardSearchQueryForwardingEnabled(snapshot) && flag)
		{
			return new RoutingConfig(SearchOperationType.TenantShardSearch, SearchEvaluationMode.QueryForwarding, new TenantShardSearchQueryExecutor());
		}
		if (IsTenantShardSearchQueryEchoingEnabled(snapshot))
		{
			if (flag)
			{
				return new RoutingConfig(SearchOperationType.TenantShardSearch, SearchEvaluationMode.QueryEchoingFull, new TenantShardSearchQueryExecutor());
			}
			return new RoutingConfig(SearchOperationType.TenantShardSearch, SearchEvaluationMode.QueryExtendedEchoingFull, new TenantShardSearchQueryExecutor());
		}
		return new RoutingConfig(SearchOperationType.Local, SearchEvaluationMode.None, null);
	}

	private static bool IsTenantShardSearchQueryForwardingEnabled(VariantConfigurationSnapshot snapshot)
	{
		return FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchTenantShardQueryForwarding);
	}

	private static bool IsTenantShardSearchQueryEchoingEnabled(VariantConfigurationSnapshot snapshot)
	{
		return FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchTenantShardQueryEchoing);
	}
}
