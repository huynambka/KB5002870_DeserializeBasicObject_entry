using System;

namespace Microsoft.Ceres.Evaluation.Operators.Graphs;

[Serializable]
public sealed class RootedOperatorGraph : OperatorGraph
{
	public OperatorBase SingleRoot => InternalGetSingleRoot();

	public RootedOperatorGraph(OperatorBase root)
		: base(root)
	{
	}

	internal RootedOperatorGraph(OperatorChain chain)
	{
		InternalAddSubgraph(chain);
	}

	public void Append(OperatorBase successor)
	{
		InsertAfter(SingleRoot, successor);
	}

	public void AppendChain(OperatorChain chain)
	{
		InsertAfter(SingleRoot, chain);
	}

	public void AddPredecessor(OperatorBase op, OperatorBase newPredecessor)
	{
		OperatorGraph.CheckNotNull(op);
		OperatorGraph.CheckNotNull(newPredecessor);
		CheckIsInGraph(op);
		CheckHasNoOwner(newPredecessor);
		InternalAddEdge(newPredecessor, op);
	}

	public void AddPredecessorGraph(OperatorBase op, RootedOperatorGraph predecessorGraph)
	{
		OperatorGraph.CheckNotNull(op);
		OperatorGraph.CheckNotNull(predecessorGraph);
		CheckIsInGraph(op);
		OperatorBase singleRoot = predecessorGraph.SingleRoot;
		InternalAddSubgraph(predecessorGraph);
		InternalAddEdge(singleRoot, op);
	}

	public RootedOperatorGraph DuplicateRootedGraph()
	{
		RootedOperatorGraph rootedOperatorGraph = DuplicateUpstreamGraph(SingleRoot);
		CopyProperties(rootedOperatorGraph);
		return rootedOperatorGraph;
	}

	public override void RemoveUpstreamGraph(OperatorBase root)
	{
		if (root == SingleRoot)
		{
			throw new OperatorGraphException("Cannot remove the root of the rooted operator graph.");
		}
		base.RemoveUpstreamGraph(root);
	}

	public override RootedOperatorGraph RemoveAndReturnUpstreamGraph(OperatorBase root)
	{
		if (root == SingleRoot)
		{
			throw new OperatorGraphException("Cannot remove the root of the rooted operator graph.");
		}
		return base.RemoveAndReturnUpstreamGraph(root);
	}

	public override string ToString()
	{
		return SingleRoot.SubgraphString;
	}
}
