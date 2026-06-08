using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class PostProcessorExecutorEvaluator : QueryPipelineEvaluatorBase<PostProcessorExecutorOperator>
{
	private sealed class PostProcessorExecutorProducer : ExecutorProducer<PostProcessorExecutorOperator>
	{
		public PostProcessorExecutorProducer(IQueryPipelineService queryPipelineService, IEvaluationContext context)
			: base("PostProcessorExecutor", queryPipelineService, context)
		{
		}
	}

	public PostProcessorExecutorEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(PostProcessorExecutorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new PostProcessorExecutorProducer(base.QueryPipelineService, context);
	}
}
