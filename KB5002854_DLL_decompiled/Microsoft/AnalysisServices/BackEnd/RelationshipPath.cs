using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.BackEnd;

internal class RelationshipPath
{
	private List<IGraphEdge> edgeList;

	private double score;

	public IGraphEdge this[int index]
	{
		get
		{
			if (index < 0 || index >= Length)
			{
				return null;
			}
			return edgeList[index];
		}
	}

	public ICollection<IGraphEdge> Edges => edgeList;

	public double Score => score;

	public int Length => edgeList.Count;

	public bool IsEmpty => edgeList.Count == 0;

	public TableHelperObject FromTable
	{
		get
		{
			if (!IsEmpty)
			{
				return edgeList.First().FromTable;
			}
			return null;
		}
	}

	public TableHelperObject ToTable
	{
		get
		{
			if (!IsEmpty)
			{
				return edgeList.Last().ToTable;
			}
			return null;
		}
	}

	public RelationshipPath()
	{
		edgeList = new List<IGraphEdge>();
		score = 0.0;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is RelationshipPath relationshipPath) || Length != relationshipPath.Length)
		{
			return false;
		}
		for (int i = 0; i < Length; i++)
		{
			if (edgeList[i] != relationshipPath.edgeList[i])
			{
				return false;
			}
		}
		return true;
	}

	public override int GetHashCode()
	{
		int num = 0;
		foreach (IGraphEdge edge in edgeList)
		{
			num ^= edge.GetHashCode();
		}
		return num;
	}

	public bool Contains(TableHelperObject table)
	{
		if (table == null)
		{
			return false;
		}
		foreach (IGraphEdge edge in Edges)
		{
			if (edge.FromTable == table || edge.ToTable == table)
			{
				return true;
			}
		}
		return false;
	}

	public void AddFront(IGraphEdge edge)
	{
		if (IsEmpty)
		{
			score = edge.LocalScore;
		}
		if (edge.LocalScore < score)
		{
			score = edge.LocalScore;
		}
		edgeList.Insert(0, edge);
	}

	public void Append(IGraphEdge edge)
	{
		if (IsEmpty)
		{
			score = edge.LocalScore;
		}
		if (edge.LocalScore < score)
		{
			score = edge.LocalScore;
		}
		edgeList.Add(edge);
	}

	public RelationshipPath SubPath(int len)
	{
		RelationshipPath relationshipPath = new RelationshipPath();
		for (int i = 0; i < len && i < Length; i++)
		{
			relationshipPath.Append(edgeList[i]);
		}
		return relationshipPath;
	}
}
