using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.BackEnd;

internal class Dijkstra
{
	private sealed class Vertex
	{
		public TableHelperObject Table { get; set; }

		public bool Known { get; set; }

		public double Score { get; set; }

		public Vertex Path { get; set; }

		public IGraphEdge Edge { get; set; }

		public Vertex(TableHelperObject table)
		{
			Table = table;
			Known = false;
			Score = 0.0;
			Path = null;
			Edge = null;
		}
	}

	private Graph<TableHelperObject, IGraphEdge> graph;

	private Dictionary<TableHelperObject, Vertex> vertexTable;

	internal IAdjacencyGraph<TableHelperObject, IGraphEdge> AdjacencyGraph { get; set; }

	public Dijkstra(Graph<TableHelperObject, IGraphEdge> graph)
	{
		if (graph == null)
		{
			throw new ArgumentNullException("graph");
		}
		this.graph = graph;
		vertexTable = null;
	}

	public RelationshipPath FindBestPath(TableHelperObject source, TableHelperObject target)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		ICollection<RelationshipPath> collection = FindBestPaths(source, new TableHelperObject[1] { target });
		if (collection != null && collection.Count > 0)
		{
			return collection.First();
		}
		return null;
	}

	public ICollection<RelationshipPath> FindBestPaths(TableHelperObject source, TableHelperObject[] targets)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (targets == null)
		{
			throw new ArgumentNullException("targets");
		}
		ICollection<RelationshipPath> collection = null;
		if (!graph.ContainsNode(source))
		{
			return collection;
		}
		if (targets != null && targets.Length > 0)
		{
			collection = new List<RelationshipPath>();
			vertexTable = CreateVertexTable();
			Run(source);
			foreach (TableHelperObject tableHelperObject in targets)
			{
				if (graph.ContainsNode(tableHelperObject))
				{
					RelationshipPath path = GetPath(tableHelperObject);
					if (path != null)
					{
						collection.Add(path);
					}
				}
			}
		}
		return collection;
	}

	internal RelationshipPath GetPath(TableHelperObject target)
	{
		RelationshipPath relationshipPath = new RelationshipPath();
		for (Vertex vertex = vertexTable[target]; vertex != null; vertex = vertex.Path)
		{
			if (vertex.Edge != null)
			{
				relationshipPath.AddFront(vertex.Edge);
			}
		}
		if (!relationshipPath.IsEmpty)
		{
			return relationshipPath;
		}
		return null;
	}

	private void Run(TableHelperObject source)
	{
		vertexTable[source].Score = 1.0;
		while (true)
		{
			double num = 0.0;
			TableHelperObject tableHelperObject = null;
			foreach (TableHelperObject key in vertexTable.Keys)
			{
				if (!vertexTable[key].Known && vertexTable[key].Score > num)
				{
					num = vertexTable[key].Score;
					tableHelperObject = key;
				}
			}
			if (tableHelperObject == null)
			{
				break;
			}
			Vertex vertex = vertexTable[tableHelperObject];
			vertex.Known = true;
			foreach (IGraphEdge edge in AdjacencyGraph.GetEdges(vertex.Table))
			{
				Vertex vertex2 = vertexTable[edge.ToTable];
				if (!vertex2.Known)
				{
					double num2 = Math.Min(vertex.Score, edge.LocalScore);
					if (vertex2.Score < num2)
					{
						vertex2.Score = num2;
						vertex2.Path = vertex;
						vertex2.Edge = edge;
					}
				}
			}
		}
	}

	private Dictionary<TableHelperObject, Vertex> CreateVertexTable()
	{
		Dictionary<TableHelperObject, Vertex> dictionary = new Dictionary<TableHelperObject, Vertex>();
		foreach (TableHelperObject node in graph.Nodes)
		{
			Vertex value = new Vertex(node);
			dictionary.Add(node, value);
		}
		return dictionary;
	}
}
