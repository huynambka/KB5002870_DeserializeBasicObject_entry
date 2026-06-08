using System;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class UnifiedOneDriveSearchRoutingSelector : IRoutingSelector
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
		return new RoutingConfig(SearchOperationType.Local, SearchEvaluationMode.None, null);
	}

	private static bool IsSubstrateSearchQueryForwardingEnabled(QueryProperties properties, VariantConfigurationSnapshot snapshot)
	{
		return FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchOdbQueryForwarding);
	}

	private static bool IsSubstrateSearchQueryEchoingEnabled(QueryProperties properties, VariantConfigurationSnapshot snapshot)
	{
		return FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchOdbQueryEchoing);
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
		if (!IsIncludedInSubstrateOdbSearchEchoing(properties, snapshot))
		{
			return false;
		}
		return true;
	}

	private bool IsIncludedInSubstrateOdbSearchForwarding(QueryProperties properties)
	{
		if (!string.IsNullOrWhiteSpace(properties.ClientType))
		{
			return properties.ClientType.Equals("OneDriveWeb", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private bool IsIncludedInSubstrateOdbSearchEchoing(QueryProperties properties, VariantConfigurationSnapshot snapshot)
	{
		if (!IsIncludedInSubstrateOdbSearchForwarding(properties) && !IsIncludedInExtendedOneDriveClients(properties))
		{
			return IsIncludedInSpHomeClients(properties, snapshot);
		}
		return true;
	}

	private bool IsIncludedInExtendedOneDriveClients(QueryProperties properties)
	{
		if (!KillSwitchControl.SubstrateSearchDisableExtendedOneDriveEchoing && !string.IsNullOrWhiteSpace(properties.ClientType))
		{
			return SubstrateAppConstants.OdbSearch.ExtendedOneDriveClients.Contains(properties.ClientType);
		}
		return false;
	}

	private bool IsIncludedInSpHomeClients(QueryProperties properties, VariantConfigurationSnapshot snapshot)
	{
		if (FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchExtendedOdbQueryEchoing) && !string.IsNullOrWhiteSpace(properties.ClientType))
		{
			return SubstrateAppConstants.OdbSearch.SPHomeClients.Contains(properties.ClientType);
		}
		return false;
	}

	private RoutingConfig GetSubstrateSearchRoutingConfig(SearchEvaluationMode queryForwarding)
	{
		return new RoutingConfig(SearchOperationType.UnifiedOneDriveSearch, queryForwarding, new SubstrateSearchQueryExecutor());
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
		if (IsIncludedInSubstrateOdbSearchForwarding(properties))
		{
			return true;
		}
		return false;
	}
}
