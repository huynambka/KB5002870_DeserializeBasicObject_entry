using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal class MultipathAdjacencyGraph : IAdjacencyGraph<TableHelperObject, IGraphEdge>
{
	private Graph<TableHelperObject, IGraphEdge> graph;

	private Dijkstra dijkstra;

	private RelationshipPath prefixPath;

	private HashSet<IGraphEdge> foundEdges;

	public MultipathAdjacencyGraph(Graph<TableHelperObject, IGraphEdge> graph, Dijkstra dijkstra, RelationshipPath prefixPath, HashSet<IGraphEdge> foundEdges)
	{
		this.graph = graph;
		this.dijkstra = dijkstra;
		this.prefixPath = prefixPath;
		this.foundEdges = foundEdges;
	}

	public ICollection<IGraphEdge> GetEdges(TableHelperObject source)
	{
		ICollection<IGraphEdge> collection = new List<IGraphEdge>();
		RelationshipPath path = dijkstra.GetPath(source);
		foreach (IGraphEdge outEdge in graph.GetOutEdges(source))
		{
			if (!foundEdges.Contains(outEdge) && (prefixPath == null || !prefixPath.Contains(outEdge.ToTable)) && (path == null || !path.Contains(outEdge.ToTable)) && outEdge.IsValid)
			{
				collection.Add(outEdge);
			}
		}
		return collection;
	}
}
