using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.Query.Pipeline.Executors;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

public abstract class ExecutorProducer<TOperator> : SingleOutputProducer<TOperator> where TOperator : OperatorBase
{
	private readonly QueryPipelineComponent queryPipelineComponent;

	private readonly string executorName;

	private readonly IEvaluationContext context;

	private FlowExecutorDescriptor flowExecutorDescriptor;

	private IUpdateableRecord holder;

	private string parentFlowName;

	public override bool ImplementsMove => false;

	protected ExecutorProducer(string executorName, IQueryPipelineService queryPipelineService, IEvaluationContext context)
	{
		this.executorName = executorName;
		this.context = context;
		queryPipelineComponent = (QueryPipelineComponent)queryPipelineService;
	}

	protected override void Initialize()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		flowExecutorDescriptor = GetExecutorDescriptor();
		TOperator val = ((RecordProducerBase<TOperator>)(object)this).Operator;
		parentFlowName = val.Owner.Name;
		QueryPipelineFlowExecutor executorForOperator = queryPipelineComponent.GetExecutorForOperator(executorName, flowExecutorDescriptor, parentFlowName);
		((FlowExecutor)executorForOperator).SetEvaluationContext(context);
		IRecordImplDescriptor val2 = RecordImplDescriptors.StandardImplementation(executorForOperator.OutputProperties.RecordSetType.RecordType);
		holder = val2.CreateUpdatableRecord();
		((RecordProducerBase<TOperator>)(object)this).OutputProperties = new RecordSetProperties(executorForOperator.OutputProperties.RecordSetType, (IRecord)(object)holder, val2);
		InitializeExecutor((FlowExecutor)(object)executorForOperator);
		queryPipelineComponent.ReleaseExecutorForOperator(executorName, executorForOperator);
	}

	protected virtual void InitializeExecutor(FlowExecutor executor)
	{
	}

	protected virtual FlowExecutorDescriptor GetExecutorDescriptor()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return new FlowExecutorDescriptor(((RecordProducerBase<TOperator>)(object)this).InputProperties.RecordSetType);
	}

	public override void ProcessRecord(IRecord record)
	{
		QueryPipelineFlowExecutor executorForOperator = queryPipelineComponent.GetExecutorForOperator(executorName, flowExecutorDescriptor, parentFlowName);
		try
		{
			IRecord val = executorForOperator.Execute(record);
			holder.UpdateFrom(val);
			base.SetNextRecord(val);
		}
		finally
		{
			queryPipelineComponent.ReleaseExecutorForOperator(executorName, executorForOperator);
		}
	}
}
