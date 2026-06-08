using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Flighting;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal static class TenantShardSearchQueryBuilder
{
	internal static JObject Build(SearchRequestConfig searchRequestConfig)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		QueryProperties queryProperties = searchRequestConfig.QueryProperties;
		JObject val = SearchRequestHelper.ConvertQueryPropertiesToJObject(queryProperties);
		JObject val2 = new JObject((object)new JProperty("RawSpoRequestBody", (object)((object)new JObject((object)new JProperty("request", (object)val))).ToString()));
		if (FlightHelper.IsFeatureEnabled(searchRequestConfig.VariantConfigurationSnapshot, ExpFeatureId.SubstrateSearchUseSearchFarmEndpoints))
		{
			JArray searchFarmMultiGeoEndpoints = SearchEndpointsHelper.GetSearchFarmMultiGeoEndpoints(searchRequestConfig);
			if (searchFarmMultiGeoEndpoints == null)
			{
				throw new ArgumentNullException("multiGeoEndpoints");
			}
			JObject val3 = new JObject((object)new JProperty("Endpoints", (object)searchFarmMultiGeoEndpoints));
			((JContainer)val2).Add((object)new JProperty("MultiGeoConfiguration", (object)val3));
			Uri uri = SearchEndpointsHelper.TryGetContextUri(searchRequestConfig.DebugMode, queryProperties);
			if (uri == null)
			{
				throw new ArgumentNullException("contextUrl retrieves from query properties is null");
			}
			((JContainer)val2).Add((object)new JProperty("SharePointContextUrl", (object)uri));
		}
		else
		{
			JArray multiGeoEndpoints = MultiGeoEndpointsHelper.GetMultiGeoEndpoints(searchRequestConfig);
			if (multiGeoEndpoints == null)
			{
				throw new ArgumentNullException("multiGeoEndpoints");
			}
			JObject val4 = new JObject((object)new JProperty("Endpoints", (object)multiGeoEndpoints));
			((JContainer)val2).Add((object)new JProperty("MultiGeoConfiguration", (object)val4));
			((JContainer)val2).Add((object)new JProperty("SearchFarmEndpointConfiguration", (object)"Msit"));
		}
		if (!KillSwitchControl.SubstrateSearchDisableScenario)
		{
			((JContainer)val2).Add((object)new JProperty("Scenario", (object)SpoQueryBuilderHelper.GetScenarioDetailsFromEvaluationMode(searchRequestConfig.RoutingConfig)));
		}
		if (FlightHelper.IsFeatureEnabled(searchRequestConfig.VariantConfigurationSnapshot, ExpFeatureId.SubstrateSearchDebugLogging))
		{
			ULS.SendTraceTag(35190176u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "3S Debug Request Logging : <name>{0}</name>", ((object)val2).ToString());
		}
		return val2;
	}
}
