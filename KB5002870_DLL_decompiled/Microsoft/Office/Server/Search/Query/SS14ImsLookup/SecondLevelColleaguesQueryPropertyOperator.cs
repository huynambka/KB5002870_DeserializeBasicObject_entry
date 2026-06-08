using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

[Operator("SecondLevelColleaguesBoost", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1)]
[Serializable]
public class SecondLevelColleaguesQueryPropertyOperator : ScopeIteratorOperatorBase<SecondLevelColleaguesQueryPropertyOperator>
{
	[Property(Name = "SecondLevelColleaguesFieldName", Description = "Specifies the name of the field used for SecondLevelColleagues ranking.", DisplayName = "SecondLevelColleagues field name", Role = "InputField")]
	public string SecondLevelColleaguesField { get; set; }

	protected override void ValidateProperties(OperatorStatus status, IList<Edge> inputEdges)
	{
	}
}
