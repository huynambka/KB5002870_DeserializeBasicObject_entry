using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class EnterpriseSearchCenterRoutingSelector : IRoutingSelector
{
	public RoutingConfig GetRoute(QueryProperties properties, VariantConfigurationSnapshot snapshot, SPContext context)
	{
		if (RoutingHelper.IsNotSupportedBy3SApi() || RoutingHelper.IsSubstrateRoutedQuery(properties))
		{
			return new RoutingConfig(SearchOperationType.Local, SearchEvaluationMode.None, null);
		}
		if (IsSubstrateSearchForwardingRouteActive(properties, snapshot, context))
		{
			return GetSubstrateSearchRoutingConfig(SearchEvaluationMode.QueryForwarding);
		}
		if (IsSubstrateSearchEchoingRouteActive(properties, snapshot, context))
		{
			return GetSubstrateSearchEchoRoutingConfig(properties, snapshot, context);
		}
		if (RoutingHelper.IsSubstrateEchoedQuery(properties))
		{
			return GetSubstrateSearchRoutingConfig(SearchEvaluationMode.Canned);
		}
		return new RoutingConfig(SearchOperationType.Local, SearchEvaluationMode.None, null);
	}

	private static bool IsEnterpriseSearchCenterQueryForwardingEnabled(QueryProperties properties, VariantConfigurationSnapshot snapshot)
	{
		if (FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchEnterpriseSearchCenterQueryForwarding))
		{
			return !RoutingHelper.IsSubstrateRoutedQuery(properties);
		}
		return false;
	}

	private static bool IsEnterpriseSearchCenterQueryEchoingEnabled(QueryProperties properties, VariantConfigurationSnapshot snapshot)
	{
		if (FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchEnterpriseSearchCenterQueryEchoing) && !RoutingHelper.IsSubstrateRoutedQuery(properties))
		{
			return !RoutingHelper.IsSubstrateEchoedQuery(properties);
		}
		return false;
	}

	private RoutingConfig GetSubstrateSearchEchoRoutingConfig(QueryProperties properties, VariantConfigurationSnapshot snapshot, SPContext context)
	{
		return GetSubstrateSearchRoutingConfig(SearchEvaluationMode.QueryEchoingFull);
	}

	private bool IsSubstrateSearchEchoingRouteActive(QueryProperties properties, VariantConfigurationSnapshot snapshot, SPContext context)
	{
		if (!IsEnterpriseSearchCenterQueryEchoingEnabled(properties, snapshot))
		{
			return false;
		}
		if (!IsIncludedInEnterpriseSearchCenterClients(properties, context) || RoutingHelper.IsNotSupportedByLss(properties))
		{
			return false;
		}
		return true;
	}

	private bool IsIncludedInEnterpriseSearchCenterClients(QueryProperties properties, SPContext context)
	{
		return RoutingHelper.IsEnterpriseSearchCenterClient(properties, context);
	}

	private RoutingConfig GetSubstrateSearchRoutingConfig(SearchEvaluationMode queryForwarding)
	{
		return new RoutingConfig(SearchOperationType.EnterpriseSearchCenter, queryForwarding, new SubstrateSearchQueryExecutor());
	}

	private bool IsSubstrateSearchForwardingRouteActive(QueryProperties properties, VariantConfigurationSnapshot snapshot, SPContext context)
	{
		if (!IsEnterpriseSearchCenterQueryForwardingEnabled(properties, snapshot))
		{
			return false;
		}
		if (RoutingHelper.IsLocalEvaluationRequested(properties))
		{
			return false;
		}
		if (IsIncludedInEnterpriseSearchCenterClients(properties, context) && !RoutingHelper.IsNotSupportedByLss(properties))
		{
			return true;
		}
		return false;
	}
}
