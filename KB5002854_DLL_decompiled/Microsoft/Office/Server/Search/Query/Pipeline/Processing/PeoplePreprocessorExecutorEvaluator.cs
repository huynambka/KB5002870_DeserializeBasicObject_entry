using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class PeoplePreprocessorExecutorEvaluator : QueryPipelineEvaluatorBase<PeoplePreprocessorExecutorOperator>
{
	private sealed class PeoplePreprocessorExecutorProducer : ExecutorProducer<PeoplePreprocessorExecutorOperator>
	{
		public PeoplePreprocessorExecutorProducer(IQueryPipelineService queryPipelineService, IEvaluationContext context)
			: base("PeoplePreprocessorExecutor", queryPipelineService, context)
		{
		}
	}

	public PeoplePreprocessorExecutorEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(PeoplePreprocessorExecutorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new PeoplePreprocessorExecutorProducer(base.QueryPipelineService, context);
	}
}
