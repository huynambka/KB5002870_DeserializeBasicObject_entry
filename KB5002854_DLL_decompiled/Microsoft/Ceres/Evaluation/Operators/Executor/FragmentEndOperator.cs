using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.Operators.Graphs;

namespace Microsoft.Ceres.Evaluation.Operators.Executor;

[Operator("FragmentEnd", MinOutputCount = 0, MaxOutputCount = 0)]
[Serializable]
public sealed class FragmentEndOperator : TypedOperatorBase<FragmentEndOperator>
{
	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
	}
}
