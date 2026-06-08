using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.Query.Pipeline.Executors;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class IndexLookupExecutorEvaluator : QueryPipelineEvaluatorBase<IndexLookupExecutorOperator>
{
	private sealed class IndexLookupExecutorProducer : ExecutorProducer<IndexLookupExecutorOperator>
	{
		private readonly IndexLookupExecutorOperator op;

		public IndexLookupExecutorProducer(IQueryPipelineService queryPipelineService, IndexLookupExecutorOperator op, IEvaluationContext context)
			: base("IndexLookupExecutor", queryPipelineService, context)
		{
			this.op = op;
		}

		protected override FlowExecutorDescriptor GetExecutorDescriptor()
		{
			return (FlowExecutorDescriptor)(object)new IndexLookupExecutorDescriptor(((RecordProducerBase<IndexLookupExecutorOperator>)(object)this).InputProperties.RecordSetType);
		}
	}

	public IndexLookupExecutorEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(IndexLookupExecutorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new IndexLookupExecutorProducer(base.QueryPipelineService, op, context);
	}
}
