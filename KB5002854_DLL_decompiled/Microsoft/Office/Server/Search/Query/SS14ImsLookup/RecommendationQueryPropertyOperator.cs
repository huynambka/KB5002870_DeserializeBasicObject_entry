using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

[Operator("RecommendedforBoost", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1)]
[Serializable]
public class RecommendationQueryPropertyOperator : ScopeIteratorOperatorBase<RecommendationQueryPropertyOperator>
{
	[Property(Name = "recommendedforFieldName", Description = "Specifies the name of the field used for recommendedfor ranking.", DisplayName = "Recommendedfor field name", Role = "InputField")]
	public string RecommendedforField { get; set; }

	protected override void ValidateProperties(OperatorStatus status, IList<Edge> inputEdges)
	{
		ValidationUtils.ValidateInputFieldExists(status, RecommendedforField, inputEdges);
	}
}
