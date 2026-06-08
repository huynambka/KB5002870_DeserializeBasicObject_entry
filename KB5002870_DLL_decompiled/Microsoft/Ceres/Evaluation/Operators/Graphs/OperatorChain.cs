using System;

namespace Microsoft.Ceres.Evaluation.Operators.Graphs;

[Serializable]
public sealed class OperatorChain : OperatorGraph
{
	public OperatorBase SingleRoot => InternalGetSingleRoot();

	public OperatorBase SingleLeaf => InternalGetSingleLeaf();

	public OperatorChain(OperatorBase root)
		: base(root)
	{
	}

	public void Append(OperatorBase successor)
	{
		InsertAfter(SingleRoot, successor);
	}

	public void AppendChain(OperatorChain chain)
	{
		InsertAfter(SingleRoot, chain);
	}

	public void Prepend(OperatorBase predecessor)
	{
		InsertBefore(SingleLeaf, predecessor);
	}

	public void PrependChain(OperatorChain subChain)
	{
		InsertBefore(SingleLeaf, subChain);
	}

	public void RemoveRoot()
	{
		InternalRemoveOperator(SingleRoot);
	}

	public void RemoveLeaf()
	{
		InternalRemoveOperator(SingleLeaf);
	}

	public OperatorChain DuplicateChain()
	{
		OperatorChain operatorChain = DuplicateTail(SingleRoot);
		CopyProperties(operatorChain);
		return operatorChain;
	}

	public OperatorChain DuplicateTail(OperatorBase subChainRoot)
	{
		OperatorGraph.CheckNotNull(subChainRoot);
		CheckIsInGraph(subChainRoot);
		OperatorBase operatorBase = subChainRoot.Duplicate();
		OperatorChain operatorChain = new OperatorChain(operatorBase);
		OperatorGraph.RecursivelyCopySubgraph(subChainRoot, operatorChain, operatorBase);
		return operatorChain;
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
