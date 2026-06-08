using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.Query.Pipeline.Executors;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class ParserExecutorEvaluator : QueryPipelineEvaluatorBase<ParserExecutorOperator>
{
	private sealed class ParserExecutorProducer : ExecutorProducer<ParserExecutorOperator>
	{
		private readonly ParserExecutorOperator _operator;

		public ParserExecutorProducer(IQueryPipelineService queryPipelineService, IEvaluationContext context, ParserExecutorOperator op)
			: base("ParserExecutor", queryPipelineService, context)
		{
			_operator = op;
		}

		protected override void InitializeExecutor(FlowExecutor executor)
		{
			if (_operator.HiddenConstraints != null && executor is ParserExecutor)
			{
				((ParserExecutor)(object)executor).HiddenConstraints = _operator.HiddenConstraints;
			}
		}
	}

	public ParserExecutorEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(ParserExecutorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new ParserExecutorProducer(base.QueryPipelineService, context, op);
	}
}
