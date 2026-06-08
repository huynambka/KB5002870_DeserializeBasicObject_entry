using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class MultiGeoSearchController
{
	internal static SubstrateResponse TryExecuteMultiGeoSearch(SearchRequestConfig searchRequest)
	{
		SearchOperationType operationType = searchRequest.RoutingConfig.OperationType;
		SearchEvaluationMode evaluationMode = searchRequest.RoutingConfig.EvaluationMode;
		if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.Url != null)
		{
			searchRequest.QueryProperties["SubstrateSearchContextWebUrl"] = SPContext.Current.Web.Url;
		}
		if (evaluationMode.IsEcho())
		{
			if (!evaluationMode.IsFullEcho())
			{
				searchRequest.QueryProperties["3SEcho"] = true;
			}
			EchoInstance.RequestEchoQuery(searchRequest, Guid.NewGuid());
			return new SubstrateResponse(SearchOperationType.Local, null);
		}
		if (evaluationMode.IsBlocking())
		{
			if (evaluationMode == SearchEvaluationMode.Canned)
			{
				return SearchController.InternalExecuteSearch(searchRequest);
			}
			return SearchController.InternalExecuteSearchWithTimeout(searchRequest);
		}
		throw new NotSupportedException($"{operationType},{evaluationMode}");
	}
}
