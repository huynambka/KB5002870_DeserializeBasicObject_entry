using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal interface IAdjacencyGraph<TNode, TEdge>
{
	ICollection<TEdge> GetEdges(TNode source);
}
