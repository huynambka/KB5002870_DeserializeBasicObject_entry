using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("StringToToken")]
[Serializable]
public class StringToTokenOperator : ScopeIteratorOperatorBase<StringToTokenOperator>
{
	public enum ScopeFunction
	{
		SetAndMode
	}

	[Property(Name = "scopeFunctions")]
	public IDictionary<string, ScopeFunction> ScopeFunctions { get; set; }

	public StringToTokenOperator()
	{
		base.ScopeNodeProcessMode = "ScopeNode";
	}

	protected override void ValidateProperties(OperatorStatus status, IList<Edge> inputEdges)
	{
	}
}
