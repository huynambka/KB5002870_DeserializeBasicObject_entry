using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.DataElementSync;
using Cobalt.Serialization;

namespace Cobalt;

public class IndexNodeEdges : ISortedDictionary<BinaryId, IndexNodeEdge>, IDictionary<BinaryId, IndexNodeEdge>, ICollection<KeyValuePair<BinaryId, IndexNodeEdge>>, IEnumerable<KeyValuePair<BinaryId, IndexNodeEdge>>, IEnumerable, IEquatable<IndexNodeEdges>, ICobaltSerializable
{
	public class Builder
	{
		private SortedDictionaryInList<BinaryId, IndexNodeEdge> _edges;

		public DataElementGraphNodeId SourceNodeId { get; set; }

		public Builder(DataElementGraphNodeId sourceNodeId)
		{
			SourceNodeId = sourceNodeId;
			_edges = new SortedDictionaryInList<BinaryId, IndexNodeEdge>();
		}

		public Builder()
		{
			_edges = new SortedDictionaryInList<BinaryId, IndexNodeEdge>();
		}

		public void Add(IndexNodeEdge edge)
		{
			_edges.Add(edge.EdgeId, edge);
		}

		public void AddRange(IEnumerable<IndexNodeEdge> edges)
		{
			foreach (IndexNodeEdge edge in edges)
			{
				Add(edge);
			}
		}

		public void Add(SimpleIndexNodeEdge edge)
		{
			Add(new IndexNodeEdge(SourceNodeId, edge.TargetNodeId, edge.EdgeId, edge.SerialNumber));
		}

		public void AddRange(IEnumerable<SimpleIndexNodeEdge> edges)
		{
			foreach (SimpleIndexNodeEdge edge in edges)
			{
				Add(edge);
			}
		}

		public bool TryGetEdge(BinaryId edgeId, out IndexNodeEdge edge)
		{
			return _edges.TryGetValue(edgeId, out edge);
		}

		public IndexNodeEdges FinishBuilder()
		{
			if (SourceNodeId.IsNil)
			{
				throw new InvalidOperationException("SourceNodeId must be set");
			}
			IndexNodeEdges result = new IndexNodeEdges(SourceNodeId, _edges);
			_edges = null;
			return result;
		}
	}

	private readonly SortedDictionaryInList<BinaryId, IndexNodeEdge> _edges;

	public DataElementGraphNodeId SourceNodeId { get; private set; }

	public int Count => _edges.Count;

	public bool IsReadOnly => true;

	IndexNodeEdge IDictionary<BinaryId, IndexNodeEdge>.this[BinaryId key]
	{
		get
		{
			return _edges[key];
		}
		set
		{
			throw new NotSupportedException("Read only");
		}
	}

	public ICollection<BinaryId> Keys => _edges.Keys;

	public ICollection<IndexNodeEdge> Values => _edges.Values;

	public IndexNodeEdges(DataElementGraphNodeId sourceNodeId, IEnumerable<IndexNodeEdge> edges)
	{
		SourceNodeId = sourceNodeId;
		_edges = new SortedDictionaryInList<BinaryId, IndexNodeEdge>();
		foreach (IndexNodeEdge edge in edges)
		{
			if (edge.SourceNodeId != sourceNodeId)
			{
				throw new ArgumentException("All edges must have the same source node id");
			}
			_edges.Add(edge.EdgeId, edge);
		}
	}

	public IndexNodeEdges(IndexNodeEdge edge)
		: this(edge.SourceNodeId, edge.AsEnumerable())
	{
	}

	public static IndexNodeEdges GetEmpty(DataElementGraphNodeId sourceNodeId)
	{
		return new IndexNodeEdges(sourceNodeId, new IndexNodeEdge[0]);
	}

	private IndexNodeEdges(DataElementGraphNodeId sourceNodeId, SortedDictionaryInList<BinaryId, IndexNodeEdge> edges)
	{
		SourceNodeId = sourceNodeId;
		_edges = edges;
	}

	public IDelayLoadedDictionaryList<BinaryId, DataElementGraphNode, DataElementGraphNodeId> GetDelayLoadedDictionaryList()
	{
		return new DelayLoadedDictionaryList<BinaryId, DataElementGraphNode, DataElementGraphNodeId>(new SortedDictionaryInList<BinaryId, DataElementGraphNodeId>(_edges.Select((KeyValuePair<BinaryId, IndexNodeEdge> x) => new KeyValuePair<BinaryId, DataElementGraphNodeId>(x.Key, x.Value.TargetNodeId))));
	}

	public ISortedDictionary<BinaryId, DataElementGraphNodeId> GetSortedDictionary()
	{
		return new SortedDictionaryInList<BinaryId, DataElementGraphNodeId>(_edges.Select((KeyValuePair<BinaryId, IndexNodeEdge> kv) => new KeyValuePair<BinaryId, DataElementGraphNodeId>(kv.Key, kv.Value.TargetNodeId)));
	}

	public bool TryGetSingleEdge(BinaryId requiredEdgeId, ErrorValue errorValue, out IndexNodeEdge edge)
	{
		if (_edges.Count == 0)
		{
			edge = default(IndexNodeEdge);
			return false;
		}
		if (_edges.Count > 1)
		{
			throw new ErrorExceptionTag(25473928u, errorValue);
		}
		edge = _edges.Values.First();
		return true;
	}

	public IEnumerator<KeyValuePair<BinaryId, IndexNodeEdge>> GetEnumerator()
	{
		return _edges.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable)_edges).GetEnumerator();
	}

	public void Add(KeyValuePair<BinaryId, IndexNodeEdge> item)
	{
		throw new NotSupportedException("Read only");
	}

	public void Clear()
	{
		throw new NotSupportedException("Read only");
	}

	public bool Contains(KeyValuePair<BinaryId, IndexNodeEdge> item)
	{
		return _edges.Contains(item);
	}

	public void CopyTo(KeyValuePair<BinaryId, IndexNodeEdge>[] array, int arrayIndex)
	{
		_edges.CopyTo(array, arrayIndex);
	}

	public bool Remove(KeyValuePair<BinaryId, IndexNodeEdge> item)
	{
		throw new NotSupportedException("Read only");
	}

	public bool ContainsKey(BinaryId key)
	{
		return _edges.ContainsKey(key);
	}

	public void Add(BinaryId key, IndexNodeEdge value)
	{
		throw new NotSupportedException("Read only");
	}

	public bool Remove(BinaryId key)
	{
		return _edges.Remove(key);
	}

	public bool TryGetValue(BinaryId key, out IndexNodeEdge value)
	{
		return _edges.TryGetValue(key, out value);
	}

	public KeyValuePair<BinaryId, IndexNodeEdge> GetAtIndex(int index)
	{
		return _edges.GetAtIndex(index);
	}

	public void SetAtIndex(int index, IndexNodeEdge value)
	{
		throw new NotSupportedException("Read only");
	}

	public int IndexOfKey(BinaryId key)
	{
		return _edges.IndexOfKey(key);
	}

	public IEnumerable<KeyValuePair<BinaryId, IndexNodeEdge>> EnumerateGreaterThanOrEqual(BinaryId key)
	{
		return _edges.EnumerateGreaterThanOrEqual(key);
	}

	public IEnumerable<KeyValuePair<BinaryId, IndexNodeEdge>> EnumerateLessThanOrEqual(BinaryId key)
	{
		return _edges.EnumerateLessThanOrEqual(key);
	}

	public bool Equals(IndexNodeEdges other)
	{
		if (object.ReferenceEquals(null, other))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (SourceNodeId == other.SourceNodeId)
		{
			return _edges.Values.SequenceEqual(other._edges.Values);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		if (obj.GetType() != GetType())
		{
			return false;
		}
		return Equals((IndexNodeEdges)obj);
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(SourceNodeId.GetHashCode(), Hashing.CombineHashes(_edges.Values));
	}

	public static IndexNodeEdges Deserialize(SerializationReader reader)
	{
		throw new NotImplementedException();
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		throw new NotImplementedException();
	}
}
