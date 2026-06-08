using System;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class PersonalRelevanceContextRoutingSelector : IRoutingSelector
{
	public RoutingConfig GetRoute(QueryProperties properties, VariantConfigurationSnapshot snapshot, SPContext context)
	{
		if (KillSwitchControl.SubstrateSearchPersonalRelevanceContext)
		{
			return new RoutingConfig(SearchOperationType.Local, SearchEvaluationMode.None, null);
		}
		if (RoutingHelper.IsSubstrateRoutedQuery(properties))
		{
			return new RoutingConfig(SearchOperationType.Local, SearchEvaluationMode.None, null);
		}
		if (FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchPersonalRelevanceContext) && RestHelper.GetQueryBoolPropertyValue(properties, "FetchPersonalRelevanceContext") == true)
		{
			return new RoutingConfig(SearchOperationType.PersonalRelevanceContext, SearchEvaluationMode.QueryForwarding, new PersonalRelevanceContextExecutor());
		}
		if (FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchPersonalRelevanceEcho))
		{
			if (RoutingHelper.IsNotSupportedBy3SApi())
			{
				return new RoutingConfig(SearchOperationType.Local, SearchEvaluationMode.None, null);
			}
			if (IsPersonalRelevanceEchoClientType(properties))
			{
				return new RoutingConfig(SearchOperationType.PersonalRelevanceContext, SearchEvaluationMode.QueryEchoingFull, new PersonalRelevanceContextExecutor());
			}
		}
		return new RoutingConfig(SearchOperationType.Local, SearchEvaluationMode.None, null);
	}

	private bool IsPersonalRelevanceEchoClientType(QueryProperties properties)
	{
		bool flag = !string.IsNullOrEmpty(properties.ClientType) && string.Compare(properties.ClientType, "SPHomeWeb", StringComparison.OrdinalIgnoreCase) == 0;
		string text = string.Empty;
		if (properties.ContainsKey("ClientFunction"))
		{
			text = properties["ClientFunction"] as string;
		}
		bool result = !string.IsNullOrEmpty(text) && string.Compare(text, "AllResults", StringComparison.OrdinalIgnoreCase) == 0;
		if (flag)
		{
			return result;
		}
		return false;
	}
}
