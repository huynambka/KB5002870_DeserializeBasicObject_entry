using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.Evaluation.Operators.Graphs.Validation;

[GraphValidator("Cycle detection", IsFailFast = true, IsMandatory = true)]
public class CycleDetectingValidator : AbstractGraphValidator
{
	private static IEnumerable<OperatorBase> OperatorGraphSuccessor(OperatorBase op)
	{
		return op.Outputs.Select((Edge o) => o.Target);
	}

	protected override void DoValidateGraph(GraphStatus status, OperatorGraph graph)
	{
		if (GraphAlgorithms.ContainsCycle(graph.Operators, OperatorGraphSuccessor))
		{
			IEnumerable<OperatorBase> involvedOperators = (from scc in GraphAlgorithms.GetStronglyConnectedComponents(graph.Operators, OperatorGraphSuccessor)
				where scc.Count() > 1
				select scc).SelectMany((IEnumerable<OperatorBase> scc) => scc);
			status.AddError("Operator graphs may not contain cycles.", involvedOperators);
		}
	}
}
