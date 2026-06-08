using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Processing;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Executors;

internal class ParserExecutorFactory : QueryPipelineFlowExecutorFactory
{
	internal ParserExecutorFactory(IEvaluatorBinder[] evaluatorBinders, IQueryPipelineService queryPipelineService)
		: base(evaluatorBinders, queryPipelineService)
	{
	}

	public override QueryPipelineFlowExecutor Create(FlowExecutorDescriptor descriptor)
	{
		return new ParserExecutor(descriptor, _OperatorExecutorFactory, _QueryPipelineService);
	}

	protected override FlowExecutorDescriptor CreateDefaultDescriptor()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return new FlowExecutorDescriptor(InputRecordDescriptors.CreateRecordDescriptorForParser());
	}
}
