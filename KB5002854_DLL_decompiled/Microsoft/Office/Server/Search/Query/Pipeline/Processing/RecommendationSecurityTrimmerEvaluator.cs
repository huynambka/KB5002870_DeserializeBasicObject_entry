using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal sealed class RecommendationSecurityTrimmerEvaluator : QueryPipelineEvaluatorBase<RecommendationSecurityTrimmerOperator>
{
	private sealed class RecommendationSecurityTrimmerProducer : ExecutorProducer<RecommendationSecurityTrimmerOperator>
	{
		public RecommendationSecurityTrimmerProducer(IQueryPipelineService queryPipelineService, IEvaluationContext context)
			: base("RecommendationSecurityTrimmerExecutor", queryPipelineService, context)
		{
		}
	}

	public RecommendationSecurityTrimmerEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(RecommendationSecurityTrimmerOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new RecommendationSecurityTrimmerProducer(base.QueryPipelineService, context);
	}
}
