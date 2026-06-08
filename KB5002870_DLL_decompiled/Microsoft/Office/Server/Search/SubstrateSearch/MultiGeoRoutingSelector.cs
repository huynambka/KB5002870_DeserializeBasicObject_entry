using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class MultiGeoRoutingSelector : IRoutingSelector
{
	public RoutingConfig GetRoute(QueryProperties properties, VariantConfigurationSnapshot snapshot, SPContext context)
	{
		if (RoutingHelper.IsNotSupportedBy3SApi())
		{
			return new RoutingConfig(SearchOperationType.Local, SearchEvaluationMode.None, null);
		}
		if (IsSubstrateSearchQueryForwardingEnabled(properties, snapshot, context) && RoutingHelper.IsMultiGeoQuery(properties, snapshot, context))
		{
			return GetMultiGeoRoutingConfig(SearchEvaluationMode.QueryForwarding);
		}
		if (IsMultiGeoEchoingRouteActive(properties, snapshot))
		{
			return GetMultiGeoEchoRoutingConfig(properties, snapshot, context);
		}
		if (RoutingHelper.IsSubstrateEchoedQuery(properties))
		{
			return GetMultiGeoRoutingConfig(SearchEvaluationMode.Canned);
		}
		return new RoutingConfig(SearchOperationType.Local, SearchEvaluationMode.None, null);
	}

	private static bool IsSubstrateSearchQueryForwardingEnabled(QueryProperties properties, VariantConfigurationSnapshot snapshot, SPContext context)
	{
		if (FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchQueryForwarding) || IsMultiGeoGAEnabled(snapshot))
		{
			return !RoutingHelper.IsSubstrateRoutedQuery(properties);
		}
		return false;
	}

	private static bool IsSubstrateSearchQueryEchoingEnabled(QueryProperties properties, VariantConfigurationSnapshot snapshot)
	{
		if (FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchQueryEchoing) && !RoutingHelper.IsSubstrateRoutedQuery(properties))
		{
			return !RoutingHelper.IsSubstrateEchoedQuery(properties);
		}
		return false;
	}

	private static bool IsMultiGeoEchoingRouteActive(QueryProperties properties, VariantConfigurationSnapshot snapshot)
	{
		if (!IsSubstrateSearchQueryEchoingEnabled(properties, snapshot))
		{
			return false;
		}
		if (RoutingHelper.IsGraphQuery(properties))
		{
			return false;
		}
		if (RoutingHelper.IsExcludedClientTypeFromSubstrateSearchForwarding(properties))
		{
			return false;
		}
		return true;
	}

	private static RoutingConfig GetMultiGeoEchoRoutingConfig(QueryProperties properties, VariantConfigurationSnapshot snapshot, SPContext context)
	{
		bool flag = RoutingHelper.IsEnterpriseSearchCenterClient(properties, context) || ((FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchQueryWithExtendedClientTypes) || IsMultiGeoGAEnabled(snapshot)) && RoutingHelper.IsPri0MultiGeoQueryClientTypes(properties));
		bool flag2 = FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchQueryEchoEvaluation);
		if (flag)
		{
			if (flag2)
			{
				return GetMultiGeoRoutingConfig(SearchEvaluationMode.QueryEchoingFull);
			}
			return GetMultiGeoRoutingConfig(SearchEvaluationMode.QueryEchoing);
		}
		if (flag2)
		{
			return GetMultiGeoRoutingConfig(SearchEvaluationMode.QueryExtendedEchoingFull);
		}
		return GetMultiGeoRoutingConfig(SearchEvaluationMode.QueryExtendedEchoing);
	}

	private static RoutingConfig GetMultiGeoRoutingConfig(SearchEvaluationMode searchEvaluationMode)
	{
		return new RoutingConfig(SearchOperationType.MultiGeoSearch, searchEvaluationMode, new MultiGeoQueryExecutor());
	}

	private static bool IsMultiGeoGAEnabled(VariantConfigurationSnapshot snapshot)
	{
		return FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchMultiGeoGA);
	}
}
