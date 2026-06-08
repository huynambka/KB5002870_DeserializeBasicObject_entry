using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.ContentEngine.Operators;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.Graphs.Validation;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

public class AnnotationsIdentityFragmentLocator : IIdentityFragmentLocator
{
	private static readonly List<OperatorBase> emptyList = new List<OperatorBase>();

	private readonly int extractsEdge;

	public AnnotationsIdentityFragmentLocator(int extractsEdge)
	{
		this.extractsEdge = extractsEdge;
	}

	public IEnumerable<OperatorBase> LocateIdentityFragment(OperatorGraph graph, OperatorBase start, ICollection<OperatorBase> inducedSubgraph, IGraphValidator currentValidator)
	{
		if (extractsEdge < 0)
		{
			return emptyList;
		}
		OperatorBase firstCommonPredecessor = OperatorFlowExtensions.GetFirstCommonPredecessor(start.Inputs.Select((Edge e) => e.Source));
		if (firstCommonPredecessor == null)
		{
			return emptyList;
		}
		OperatorBase source = start.Inputs[extractsEdge].Source;
		return OperatorFlowExtensions.GetBoundedSubgraph(graph, source, firstCommonPredecessor);
	}
}
