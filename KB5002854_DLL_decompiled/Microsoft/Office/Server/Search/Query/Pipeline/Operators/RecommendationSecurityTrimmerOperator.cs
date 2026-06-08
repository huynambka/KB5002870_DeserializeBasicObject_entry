using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Office.Server.Search.Query.Pipeline.Executors;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("RecommendationSecurityTrimmer", Description = "Security trims recommendedfor:URL queries")]
[Serializable]
public sealed class RecommendationSecurityTrimmerOperator : QueryPipelineOperatorBase<RecommendationSecurityTrimmerOperator>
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
		RecommendationSecurityTrimmerOperator recommendationSecurityTrimmerOperator = (RecommendationSecurityTrimmerOperator)copy;
		recommendationSecurityTrimmerOperator.QueryPipelineComponent = QueryPipelineComponent;
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		if (status == null || inputEdges == null)
		{
			throw new ArgumentNullException("status||inputEdges");
		}
		FlowExecutorDescriptor descriptor = new FlowExecutorDescriptor(inputEdges[0].RecordSetType);
		QueryPipelineFlowExecutor executorForOperator = QueryPipelineComponent.GetExecutorForOperator("RecommendationSecurityTrimmerExecutor", descriptor, base.Owner.Name);
		executorForOperator.ValidateAndType(status);
		base.Specification = executorForOperator.Specification;
		QueryPipelineComponent.ReleaseExecutorForOperator("RecommendationSecurityTrimmerExecutor", executorForOperator);
	}
}
