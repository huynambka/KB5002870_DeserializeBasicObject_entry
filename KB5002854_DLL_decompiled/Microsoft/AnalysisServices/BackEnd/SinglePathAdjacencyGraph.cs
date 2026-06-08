using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal class SinglePathAdjacencyGraph : IAdjacencyGraph<TableHelperObject, IGraphEdge>
{
	private Graph<TableHelperObject, IGraphEdge> graph;

	private Dijkstra dijkstra;

	public SinglePathAdjacencyGraph(Graph<TableHelperObject, IGraphEdge> graph, Dijkstra dijkstra)
	{
		this.graph = graph;
		this.dijkstra = dijkstra;
	}

	public ICollection<IGraphEdge> GetEdges(TableHelperObject source)
	{
		ICollection<IGraphEdge> collection = new List<IGraphEdge>();
		RelationshipPath path = dijkstra.GetPath(source);
		foreach (IGraphEdge outEdge in graph.GetOutEdges(source))
		{
			if ((path == null || !path.Contains(outEdge.ToTable)) && outEdge.IsValid)
			{
				collection.Add(outEdge);
			}
		}
		return collection;
	}
}
