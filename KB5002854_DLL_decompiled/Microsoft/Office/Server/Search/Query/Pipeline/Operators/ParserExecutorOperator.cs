using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Office.Server.Search.Query.Pipeline.Executors;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("ParserExecutor", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1)]
[Serializable]
public class ParserExecutorOperator : QueryPipelineOperatorBase<ParserExecutorOperator>, ITransformationBasedOperator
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

	[Property(Name = "hiddenConstraints", DefaultValue = null)]
	public string HiddenConstraints { get; set; }

	protected override void OnDuplicate(NamedPlugIn copy)
	{
		ParserExecutorOperator parserExecutorOperator = (ParserExecutorOperator)copy;
		parserExecutorOperator.QueryPipelineComponent = QueryPipelineComponent;
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		QueryPipelineFlowExecutor executorForOperator = QueryPipelineComponent.GetExecutorForOperator("ParserExecutor", new FlowExecutorDescriptor(inputEdges[0].RecordSetType), base.Owner.Name);
		executorForOperator.ValidateAndType(status);
		base.Specification = executorForOperator.Specification;
		QueryPipelineComponent.ReleaseExecutorForOperator("ParserExecutor", executorForOperator);
	}
}
