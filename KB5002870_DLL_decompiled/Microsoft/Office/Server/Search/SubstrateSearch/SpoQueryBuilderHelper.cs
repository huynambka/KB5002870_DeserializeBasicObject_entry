namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class SpoQueryBuilderHelper
{
	internal static string GetScenarioDetailsFromEvaluationMode(RoutingConfig routingConfig)
	{
		string empty = string.Empty;
		switch (routingConfig.EvaluationMode)
		{
		case SearchEvaluationMode.None:
			empty = "None";
			break;
		case SearchEvaluationMode.QueryForwarding:
			empty = "ForwardedRequest";
			break;
		case SearchEvaluationMode.Canned:
		case SearchEvaluationMode.QueryEchoing:
		case SearchEvaluationMode.QueryExtendedEchoing:
			empty = "EchoRequest";
			break;
		case SearchEvaluationMode.QueryEchoingFull:
		case SearchEvaluationMode.QueryExtendedEchoingFull:
			empty = "FullEchoRequest";
			break;
		default:
			empty = "UnsupportedEvaluationMode";
			break;
		}
		string empty2 = string.Empty;
		return string.Format("{0}.{1}_{2}", "spoquery", routingConfig.OperationType switch
		{
			SearchOperationType.TenantShardSearch => "Search_TenantShardSearch", 
			SearchOperationType.MultiGeoSearch => "Search_MultiGeo", 
			_ => "UnsupportedOperationType", 
		}, empty);
	}
}
