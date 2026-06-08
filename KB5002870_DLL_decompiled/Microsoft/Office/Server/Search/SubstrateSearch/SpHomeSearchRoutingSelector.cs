using System;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class SpHomeSearchRoutingSelector : IRoutingSelector
{
	public RoutingConfig GetRoute(QueryProperties properties, VariantConfigurationSnapshot snapshot, SPContext context)
	{
		if (RoutingHelper.IsNotSupportedBy3SApi() || RoutingHelper.IsSubstrateRoutedQuery(properties))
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

	private static bool IsSubstrateSearchQueryForwardingEnabled(QueryProperties properties, VariantConfigurationSnapshot snapshot)
	{
		if (FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchSpHomeQueryForwarding))
		{
			return !RoutingHelper.IsSubstrateRoutedQuery(properties);
		}
		return false;
	}

	private static bool IsSubstrateSearchQueryEchoingEnabled(QueryProperties properties, VariantConfigurationSnapshot snapshot)
	{
		if (FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchSpHomeQueryEchoing) && !RoutingHelper.IsSubstrateRoutedQuery(properties))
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
		if (!IsSubstrateSearchQueryEchoingEnabled(properties, snapshot))
		{
			return false;
		}
		if (!IsIncludedInSubstrateSpHomeSearchEchoing(properties))
		{
			return false;
		}
		return true;
	}

	private bool IsIncludedInSubstrateSpHomeSearchForwarding(QueryProperties properties)
	{
		if (!string.IsNullOrWhiteSpace(properties.ClientType))
		{
			return SubstrateAppConstants.SpHomeSearch.SPHomeClients.Contains(properties.ClientType);
		}
		return false;
	}

	private bool IsIncludedInSubstrateSpHomeSearchEchoing(QueryProperties properties)
	{
		if (!IsSpHomeWebClient(properties))
		{
			return IsIncludedInSpHomeClients(properties);
		}
		return true;
	}

	private bool IsSpHomeWebClient(QueryProperties properties)
	{
		if (!string.IsNullOrWhiteSpace(properties.ClientType))
		{
			return properties.ClientType.Equals("SPHomeWeb", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private bool IsIncludedInSpHomeClients(QueryProperties properties)
	{
		if (!KillSwitchControl.SubstrateSearchDisableSPHomeEchoing && !string.IsNullOrWhiteSpace(properties.ClientType))
		{
			return SubstrateAppConstants.SpHomeSearch.SPHomeClients.Contains(properties.ClientType);
		}
		return false;
	}

	private RoutingConfig GetSubstrateSearchRoutingConfig(SearchEvaluationMode queryForwarding)
	{
		return new RoutingConfig(SearchOperationType.SpHomeSearch, queryForwarding, new SubstrateSearchQueryExecutor());
	}

	private bool IsSubstrateSearchForwardingRouteActive(QueryProperties properties, VariantConfigurationSnapshot snapshot)
	{
		if (!IsSubstrateSearchQueryForwardingEnabled(properties, snapshot))
		{
			return false;
		}
		if (RoutingHelper.IsLocalEvaluationRequested(properties))
		{
			return false;
		}
		if (IsIncludedInSubstrateSpHomeSearchForwarding(properties))
		{
			return true;
		}
		return false;
	}
}
