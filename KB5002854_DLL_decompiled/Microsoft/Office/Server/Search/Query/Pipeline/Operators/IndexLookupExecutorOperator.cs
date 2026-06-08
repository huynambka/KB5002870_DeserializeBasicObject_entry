using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Office.Server.Search.Query.Pipeline.Executors;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("IndexLookupExecutor", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1)]
[Serializable]
public class IndexLookupExecutorOperator : QueryPipelineOperatorBase<IndexLookupExecutorOperator>
{
	[NonSerialized]
	private QueryPipelineComponent queryPipelineComponent;

	internal QueryPipelineComponent QueryPipelineComponent
	{
		private get
		{
			return queryPipelineComponent;
		}
		set
		{
			queryPipelineComponent = value;
		}
	}

	protected override void OnDuplicate(NamedPlugIn copy)
	{
		IndexLookupExecutorOperator indexLookupExecutorOperator = (IndexLookupExecutorOperator)copy;
		indexLookupExecutorOperator.QueryPipelineComponent = QueryPipelineComponent;
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		QueryPipelineFlowExecutor executorForOperator = QueryPipelineComponent.GetExecutorForOperator("IndexLookupExecutor", (FlowExecutorDescriptor)(object)new IndexLookupExecutorDescriptor(inputEdges[0].RecordSetType), base.Owner.Name);
		executorForOperator.ValidateAndType(status);
		base.Specification = executorForOperator.Specification;
		QueryPipelineComponent.ReleaseExecutorForOperator("IndexLookupExecutor", executorForOperator);
	}
}
