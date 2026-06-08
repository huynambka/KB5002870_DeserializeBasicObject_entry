using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.Engine;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Executors;

internal interface IQueryPipelineFlowExecutor : ISimpleFlowExecutor
{
	bool IsTimedOut { get; }

	IRecord Execute(KeywordQueryProperties keywordProperties);

	void Reset();

	void Abort();

	void AbortOnTimeout();

	IUpdateableRecord GetSingleInput();
}
