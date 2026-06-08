using System;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class ScenarioContext
{
	internal string ClientType { get; private set; }

	internal SearchEvaluationMode EvaluationMode { get; private set; }

	internal SearchOperationType SearchOperationType { get; private set; }

	internal Guid SpSiteSubscriptionId { get; private set; }

	internal ScenarioContext(SearchEvaluationMode evaluationMode, SearchOperationType operationType, Guid spSiteSubscriptionId, string clientType)
	{
		ClientType = clientType;
		EvaluationMode = evaluationMode;
		SearchOperationType = operationType;
		SpSiteSubscriptionId = spSiteSubscriptionId;
	}
}
