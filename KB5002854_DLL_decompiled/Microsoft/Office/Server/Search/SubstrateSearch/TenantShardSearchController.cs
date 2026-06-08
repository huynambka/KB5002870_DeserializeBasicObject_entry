using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class TenantShardSearchController
{
	internal static SubstrateResponse TryExecuteTenantShardSearch(SearchRequestConfig searchRequest)
	{
		SearchOperationType operationType = searchRequest.RoutingConfig.OperationType;
		SearchEvaluationMode evaluationMode = searchRequest.RoutingConfig.EvaluationMode;
		if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.Url != null)
		{
			searchRequest.QueryProperties["SubstrateSearchContextWebUrl"] = SPContext.Current.Web.Url;
		}
		if (evaluationMode.IsFullEcho())
		{
			if (FlightHelper.IsFeatureEnabled(searchRequest.VariantConfigurationSnapshot, ExpFeatureId.SearchClaimSetCompareMode))
			{
				string serializedClaimSet = IdentityHelper.GetSerializedClaimSet();
				if (!string.IsNullOrWhiteSpace(serializedClaimSet))
				{
					searchRequest.QueryProperties["SharePointClaimSet"] = serializedClaimSet;
				}
			}
			searchRequest.QueryProperties["3SEcho"] = true;
			EchoInstance.RequestEchoQuery(searchRequest, Guid.NewGuid());
			return new SubstrateResponse(SearchOperationType.Local, null);
		}
		if (evaluationMode.IsBlocking())
		{
			return SearchController.InternalExecuteSearchWithTimeout(searchRequest);
		}
		throw new NotSupportedException($"{operationType},{evaluationMode}");
	}
}
