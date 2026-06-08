namespace Microsoft.AnalysisServices.BackEnd;

internal class DfsVisitorBase<TNode, TEdge> : IDfsVisitor<TNode, TEdge>
{
	public virtual VisitResult Visit(TNode node)
	{
		return VisitResult.Continue;
	}

	public virtual VisitResult Visited(TNode node)
	{
		return VisitResult.Continue;
	}

	public virtual VisitResult Visit(TEdge edge, TNode from, TNode to, DfsEdgeType edgeType)
	{
		return VisitResult.Continue;
	}
}
