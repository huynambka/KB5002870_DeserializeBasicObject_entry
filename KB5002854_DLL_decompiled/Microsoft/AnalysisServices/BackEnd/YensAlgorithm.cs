using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.BackEnd;

internal class YensAlgorithm
{
	private sealed class PathComparer : IComparer<RelationshipPath>
	{
		public int Compare(RelationshipPath x, RelationshipPath y)
		{
			if (x == y)
			{
				return 0;
			}
			if (x.Score < y.Score)
			{
				return -1;
			}
			if (x.Score > y.Score)
			{
				return 1;
			}
			int hashCode = x.GetHashCode();
			int hashCode2 = y.GetHashCode();
			if (hashCode < hashCode2)
			{
				return -1;
			}
			if (hashCode > hashCode2)
			{
				return 1;
			}
			return 0;
		}
	}

	private Graph<TableHelperObject, IGraphEdge> graph;

	private Dijkstra dijkstra;

	private HashSet<IGraphEdge> foundEdges;

	private RelationshipPath lastFoundPath;

	private RelationshipPath nextPath;

	private SortedList<RelationshipPath, double> potentialPaths;

	private bool doneSearching;

	public YensAlgorithm(Graph<TableHelperObject, IGraphEdge> graph, RelationshipPath bestPath)
	{
		if (graph == null)
		{
			throw new ArgumentNullException("graph");
		}
		if (bestPath == null)
		{
			throw new ArgumentNullException("bestPath");
		}
		this.graph = graph;
		dijkstra = new Dijkstra(graph);
		foundEdges = new HashSet<IGraphEdge>();
		potentialPaths = new SortedList<RelationshipPath, double>(new PathComparer());
		nextPath = bestPath;
		doneSearching = false;
		GetNextPath();
	}

	public RelationshipPath PeekNextPath()
	{
		if (nextPath == null && !doneSearching)
		{
			FindNextPath();
		}
		return nextPath;
	}

	public RelationshipPath GetNextPath()
	{
		RelationshipPath relationshipPath = PeekNextPath();
		if (relationshipPath == null)
		{
			return null;
		}
		foreach (IGraphEdge edge in relationshipPath.Edges)
		{
			foundEdges.Add(edge);
		}
		lastFoundPath = relationshipPath;
		nextPath = null;
		return relationshipPath;
	}

	private void FindNextPath()
	{
		if (nextPath != null)
		{
			return;
		}
		for (int i = 0; i < lastFoundPath.Length; i++)
		{
			RelationshipPath relationshipPath = lastFoundPath.SubPath(i);
			dijkstra.AdjacencyGraph = new MultipathAdjacencyGraph(graph, dijkstra, relationshipPath, foundEdges);
			RelationshipPath relationshipPath2 = dijkstra.FindBestPath(lastFoundPath[i].FromTable, lastFoundPath.ToTable);
			if (relationshipPath2 == null)
			{
				continue;
			}
			foreach (IGraphEdge edge in relationshipPath2.Edges)
			{
				relationshipPath.Append(edge);
			}
			if (!potentialPaths.ContainsKey(relationshipPath))
			{
				potentialPaths.Add(relationshipPath, relationshipPath.Score);
			}
		}
		SetNextPath();
		if (nextPath == null)
		{
			doneSearching = true;
		}
	}

	private void SetNextPath()
	{
		while (potentialPaths.Count > 0)
		{
			RelationshipPath key = potentialPaths.Last().Key;
			potentialPaths.Remove(key);
			foreach (IGraphEdge edge in key.Edges)
			{
				if (!foundEdges.Contains(edge))
				{
					nextPath = key;
					return;
				}
			}
		}
	}
}
