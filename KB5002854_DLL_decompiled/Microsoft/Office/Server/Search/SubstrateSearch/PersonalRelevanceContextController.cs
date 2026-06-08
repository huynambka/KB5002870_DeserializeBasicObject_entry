using System;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class PersonalRelevanceContextController
{
	internal static SubstrateResponse TryExecutePersonalRelevanceContext(SearchRequestConfig searchRequest)
	{
		SearchOperationType operationType = searchRequest.RoutingConfig.OperationType;
		SearchEvaluationMode evaluationMode = searchRequest.RoutingConfig.EvaluationMode;
		if (evaluationMode.IsEcho())
		{
			EchoInstance.RequestEchoQuery(searchRequest, Guid.NewGuid());
			return new SubstrateResponse(SearchOperationType.Local, null);
		}
		if (evaluationMode.IsBlocking())
		{
			return SearchController.InternalExecuteSearch(searchRequest);
		}
		throw new NotSupportedException($"{operationType},{evaluationMode}");
	}
}
