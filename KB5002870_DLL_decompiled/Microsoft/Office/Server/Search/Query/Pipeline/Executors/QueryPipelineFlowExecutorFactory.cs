using Microsoft.Ceres.Evaluation.Engine;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Processing;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Executors;

internal abstract class QueryPipelineFlowExecutorFactory : FlowExecutorFactory<QueryPipelineFlowExecutor>
{
	protected FlowExecutorDescriptor _DefaultDescriptor;

	protected IQueryPipelineService _QueryPipelineService;

	protected OperatorExecutorFactory _OperatorExecutorFactory;

	protected FlowExecutorDescriptor DefaultDescriptor
	{
		get
		{
			if (_DefaultDescriptor == null)
			{
				_DefaultDescriptor = CreateDefaultDescriptor();
			}
			return _DefaultDescriptor;
		}
	}

	protected QueryPipelineFlowExecutorFactory(IEvaluatorBinder[] evaluatorBinders, IQueryPipelineService queryPipelineService)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		EvaluatorFactory val = new EvaluatorFactory();
		foreach (IEvaluatorBinder val2 in evaluatorBinders)
		{
			val.Register(val2);
		}
		_OperatorExecutorFactory = new OperatorExecutorFactory(val);
		_QueryPipelineService = queryPipelineService;
	}

	protected abstract FlowExecutorDescriptor CreateDefaultDescriptor();

	public override QueryPipelineFlowExecutor Create()
	{
		return ((FlowExecutorFactory<QueryPipelineFlowExecutor>)this).Create(DefaultDescriptor);
	}
}
