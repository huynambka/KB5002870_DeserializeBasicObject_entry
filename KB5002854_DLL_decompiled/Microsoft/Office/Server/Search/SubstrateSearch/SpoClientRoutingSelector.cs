using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class SpoClientRoutingSelector : IRoutingSelector
{
	public RoutingConfig GetRoute(QueryProperties properties, VariantConfigurationSnapshot snapshot, SPContext context)
	{
		if (RoutingHelper.IsNotSupportedBy3SApi() || RoutingHelper.IsSubstrateRoutedQuery(properties) || RoutingHelper.IsNotSupportedByLss(properties))
		{
			return new RoutingConfig(SearchOperationType.Local, SearchEvaluationMode.None, null);
		}
		if (IsSubstrateSearchForwardingRouteActive(properties, snapshot))
		{
			return GetSubstrateSearchRoutingConfig(SearchEvaluationMode.QueryForwarding);
		}
		if (IsSubstrateSearchEchoingRouteActive(properties, snapshot))
		{
			return GetSubstrateSearchEchoRoutingConfig(properties, snapshot, context);
		}
		if (RoutingHelper.IsSubstrateEchoedQuery(properties))
		{
			return GetSubstrateSearchRoutingConfig(SearchEvaluationMode.Canned);
		}
		return new RoutingConfig(SearchOperationType.Local, SearchEvaluationMode.None, null);
	}

	private static bool IsSpoClientQueryForwardingEnabled(QueryProperties properties, VariantConfigurationSnapshot snapshot)
	{
		if (FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchSpoClientQueryForwarding))
		{
			return !RoutingHelper.IsSubstrateRoutedQuery(properties);
		}
		return false;
	}

	private static bool IsSpoClientQueryEchoingEnabled(QueryProperties properties, VariantConfigurationSnapshot snapshot)
	{
		if (FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchSpoClientQueryEchoing) && !RoutingHelper.IsSubstrateRoutedQuery(properties))
		{
			return !RoutingHelper.IsSubstrateEchoedQuery(properties);
		}
		return false;
	}

	private RoutingConfig GetSubstrateSearchEchoRoutingConfig(QueryProperties properties, VariantConfigurationSnapshot snapshot, SPContext context)
	{
		return GetSubstrateSearchRoutingConfig(SearchEvaluationMode.QueryEchoingFull);
	}

	private bool IsSubstrateSearchEchoingRouteActive(QueryProperties properties, VariantConfigurationSnapshot snapshot)
	{
		if (!IsSpoClientQueryEchoingEnabled(properties, snapshot))
		{
			return false;
		}
		if (!IsIncludedInSpoClient(properties))
		{
			return false;
		}
		return true;
	}

	private bool IsIncludedInSpoClient(QueryProperties properties)
	{
		if (!string.IsNullOrWhiteSpace(properties.ClientType))
		{
			return SubstrateAppConstants.SpoClient.SpoClients.Contains(properties.ClientType);
		}
		return false;
	}

	private RoutingConfig GetSubstrateSearchRoutingConfig(SearchEvaluationMode queryForwarding)
	{
		return new RoutingConfig(SearchOperationType.SpoClient, queryForwarding, new SubstrateSearchQueryExecutor());
	}

	private bool IsSubstrateSearchForwardingRouteActive(QueryProperties properties, VariantConfigurationSnapshot snapshot)
	{
		if (!IsSpoClientQueryForwardingEnabled(properties, snapshot))
		{
			return false;
		}
		if (RoutingHelper.IsLocalEvaluationRequested(properties))
		{
			return false;
		}
		if (IsIncludedInSpoClient(properties))
		{
			return true;
		}
		return false;
	}
}
