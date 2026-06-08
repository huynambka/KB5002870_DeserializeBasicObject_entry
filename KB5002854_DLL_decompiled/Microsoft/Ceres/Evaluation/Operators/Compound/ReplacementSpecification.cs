using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.Operators.Graphs;

namespace Microsoft.Ceres.Evaluation.Operators.Compound;

public class ReplacementSpecification
{
	private List<KeyValuePair<OperatorBase, OperatorBase>> edgeMap;

	private readonly List<OperatorBase> operatorsToRemove = new List<OperatorBase>();

	private static readonly IList<KeyValuePair<OperatorBase, OperatorBase>> NoEdges = new List<KeyValuePair<OperatorBase, OperatorBase>>(0).AsReadOnly();

	public OperatorGraph Replacement { get; private set; }

	public string GraphNamespace { get; private set; }

	public IEnumerable<OperatorBase> OperatorsToRemove => operatorsToRemove;

	public IEnumerable<KeyValuePair<OperatorBase, OperatorBase>> Edges => edgeMap ?? NoEdges;

	public ReplacementSpecification(OperatorGraph replacement)
		: this(replacement, null)
	{
	}

	public ReplacementSpecification(OperatorGraph replacement, string graphNamespace)
	{
		Replacement = replacement;
		GraphNamespace = graphNamespace;
	}

	public ReplacementSpecification AddEdge(OperatorBase from, OperatorBase to)
	{
		if (edgeMap == null)
		{
			edgeMap = new List<KeyValuePair<OperatorBase, OperatorBase>>(2);
		}
		edgeMap.Add(new KeyValuePair<OperatorBase, OperatorBase>(from, to));
		return this;
	}

	public ReplacementSpecification AddOperatorToRemove(OperatorBase op)
	{
		operatorsToRemove.Add(op);
		return this;
	}
}
