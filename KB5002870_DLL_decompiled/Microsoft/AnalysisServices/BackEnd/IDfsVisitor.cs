namespace Microsoft.AnalysisServices.BackEnd;

internal interface IDfsVisitor<TNode, TEdge>
{
	VisitResult Visit(TNode node);

	VisitResult Visited(TNode node);

	VisitResult Visit(TEdge edge, TNode from, TNode to, DfsEdgeType edgeType);
}
