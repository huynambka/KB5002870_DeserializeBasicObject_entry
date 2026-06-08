using System;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class RoutingConfig
{
	internal bool IsActive
	{
		get
		{
			if (OperationType == SearchOperationType.Local || EvaluationMode == SearchEvaluationMode.None)
			{
				return false;
			}
			return true;
		}
	}

	internal SearchOperationType OperationType { get; private set; }

	internal SearchEvaluationMode EvaluationMode { get; private set; }

	internal IQueryExecutor QueryExecutor { get; private set; }

	internal RoutingConfig(SearchOperationType operationType, SearchEvaluationMode evaluationMode, IQueryExecutor queryExecutor)
	{
		if (operationType == SearchOperationType.Local && evaluationMode != SearchEvaluationMode.None)
		{
			throw new NotSupportedException("Only SearchEvaluationMode.None is supported for SearchOperationType.Local");
		}
		OperationType = operationType;
		EvaluationMode = evaluationMode;
		QueryExecutor = queryExecutor;
	}
}
