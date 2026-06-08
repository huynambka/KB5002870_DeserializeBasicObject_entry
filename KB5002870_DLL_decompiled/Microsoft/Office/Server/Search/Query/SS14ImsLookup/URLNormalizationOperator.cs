using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

[Operator("URLNormalization", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1)]
[Serializable]
public class URLNormalizationOperator : ScopeIteratorOperatorBase<URLNormalizationOperator>
{
	protected override void ValidateProperties(OperatorStatus status, IList<Edge> inputEdges)
	{
	}
}
