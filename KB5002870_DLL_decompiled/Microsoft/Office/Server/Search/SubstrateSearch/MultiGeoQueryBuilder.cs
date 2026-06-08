using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Flighting;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal static class MultiGeoQueryBuilder
{
	private const int MaxRowLimitConstraint = 500;

	private const string ListItemIdPropertyName = "ListItemId";

	private static readonly string[] PropertiesToSkip = new string[1] { "ListItemId" };

	internal static JObject Build(SearchRequestConfig searchRequestConfig)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		if (!KillSwitchControl.SubstrateSearchPropertyUpdate)
		{
			UpdateQueryProperties(searchRequestConfig.QueryProperties);
		}
		JObject val = SearchRequestHelper.ConvertQueryPropertiesToJObject(searchRequestConfig.QueryProperties, PropertiesToSkip);
		JObject val2 = new JObject((object)new JProperty("RawSpoRequestBody", (object)((object)new JObject((object)new JProperty("request", (object)val))).ToString()));
		if (FlightHelper.IsFeatureEnabled(searchRequestConfig.VariantConfigurationSnapshot, ExpFeatureId.SubstrateSearchDebugLogging))
		{
			string text = ((object)new JObject((object)new JProperty("request", (object)val))).ToString();
			ULS.SendTraceTag(25041092u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "3S Debug Request Logging : <name>{0}</name>", text);
		}
		JArray multiGeoEndpoints = MultiGeoEndpointsHelper.GetMultiGeoEndpoints(searchRequestConfig);
		if (multiGeoEndpoints != null)
		{
			JObject val3 = new JObject((object)new JProperty("Endpoints", (object)multiGeoEndpoints));
			((JContainer)val2).Add((object)new JProperty("MultiGeoConfiguration", (object)val3));
			if (!KillSwitchControl.SubstrateSearchDisableScenario)
			{
				((JContainer)val2).Add((object)new JProperty("Scenario", (object)SpoQueryBuilderHelper.GetScenarioDetailsFromEvaluationMode(searchRequestConfig.RoutingConfig)));
			}
			return val2;
		}
		throw new ArgumentNullException("multiGeoEndpoints");
	}

	private static void UpdateQueryProperties(QueryProperties properties)
	{
		if (properties.StartRow == 0 && properties.RowLimit > 500)
		{
			properties.RowLimit = 500;
		}
	}
}
