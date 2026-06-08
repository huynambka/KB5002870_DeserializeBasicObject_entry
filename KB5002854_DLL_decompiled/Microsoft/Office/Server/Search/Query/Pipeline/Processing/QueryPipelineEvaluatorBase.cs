using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal abstract class QueryPipelineEvaluatorBase<TOperator> : ProducerEvaluator<TOperator> where TOperator : OperatorBase
{
	protected IQueryPipelineService QueryPipelineService { get; private set; }

	internal QueryPipelineEvaluatorBase(IQueryPipelineService service)
	{
		QueryPipelineService = service;
	}
}
