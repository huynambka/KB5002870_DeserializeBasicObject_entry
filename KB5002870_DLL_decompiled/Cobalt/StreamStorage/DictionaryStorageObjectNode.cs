using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;

namespace Cobalt.StreamStorage;

public class DictionaryStorageObjectNode : StorageObjectNode, IDictionaryStorageObject, IStorageObject, ISortedDictionary<BinaryId, IStorageObject>, IDictionary<BinaryId, IStorageObject>, ICollection<KeyValuePair<BinaryId, IStorageObject>>, IEnumerable<KeyValuePair<BinaryId, IStorageObject>>, IEnumerable
{
	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 35u);

	public override string FriendlyName => "Dictionary";

	public override string DiagnosticNodeString => "Dictionary";

	public int Count => base.ChildDictionary.Count;

	public bool IsReadOnly => false;

	IStorageObject IDictionary<BinaryId, IStorageObject>.this[BinaryId key]
	{
		get
		{
			if (!TryGetValue(key, out var value))
			{
				throw new KeyNotFoundException();
			}
			return value;
		}
		set
		{
			Add(key, value, okIfExists: true);
		}
	}

	public ICollection<BinaryId> Keys
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public ICollection<IStorageObject> Values
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public static void Register()
	{
		IndexNode.Register(new DataElementGraphNodeType(IdSpace.Core, 35u), (DataElementGraphNodeId id, IndexNodeMetadata nodeMetadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> indexNodeEdges) => new DictionaryStorageObjectNode(id, nodeMetadata, indexNodeEdges), (DataElementGraphUpdate graph, DataElementGraphNodeId id) => new DictionaryStorageObjectNode(graph, id));
	}

	public DictionaryStorageObjectNode(DataElementGraphUpdate update, DataElementGraphNodeId id)
		: base(update, id)
	{
	}

	public DictionaryStorageObjectNode(DataElementGraphUpdate update)
		: base(update)
	{
	}

	public DictionaryStorageObjectNode(DataElementGraphNodeId id, IndexNodeMetadata metadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges)
		: base(id, metadata, edges)
	{
	}

	public DictionaryStorageObjectNode(DataElementGraphNodeId id, IndexNodeEdges edges, int refCount = 0)
		: base(id, edges, refCount)
	{
	}

	public DictionaryStorageObjectNode(DataElementGraphNodeId id, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges, int refCount = 0)
		: base(id, edges, refCount)
	{
	}

	public IEnumerator<KeyValuePair<BinaryId, IStorageObject>> GetEnumerator()
	{
		return base.ChildDictionary.KeyNodePairs.Select((KeyValuePair<BinaryId, DataElementGraphNode> kv) => new KeyValuePair<BinaryId, IStorageObject>(kv.Key, StorageObjectFromValueNode(kv.Value))).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(KeyValuePair<BinaryId, IStorageObject> item)
	{
		throw new NotImplementedException();
	}

	public void Clear()
	{
		throw new NotImplementedException();
	}

	public bool Contains(KeyValuePair<BinaryId, IStorageObject> item)
	{
		throw new NotImplementedException();
	}

	public void CopyTo(KeyValuePair<BinaryId, IStorageObject>[] array, int arrayIndex)
	{
		throw new NotImplementedException();
	}

	public bool Remove(KeyValuePair<BinaryId, IStorageObject> item)
	{
		throw new NotImplementedException();
	}

	public bool ContainsKey(BinaryId key)
	{
		return base.ChildDictionary.ContainsKey(key);
	}

	public void Add(BinaryId key, IStorageObject value)
	{
		Add(key, value, okIfExists: false);
	}

	public bool Remove(BinaryId key)
	{
		return base.ChildDictionary.Remove(key);
	}

	public bool TryGetValue(BinaryId key, out IStorageObject value)
	{
		if (!base.ChildDictionary.TryGetValue(key, out var value2))
		{
			value = null;
			return false;
		}
		value = StorageObjectFromValueNode(value2);
		return true;
	}

	public KeyValuePair<BinaryId, IStorageObject> GetAtIndex(int index)
	{
		throw new NotImplementedException();
	}

	public void SetAtIndex(int index, IStorageObject value)
	{
		base.ChildDictionary.SetAtIndex(index, NodeFromStorageObject(value));
	}

	public int IndexOfKey(BinaryId key)
	{
		return base.ChildDictionary.IndexOfKey(key);
	}

	public IEnumerable<KeyValuePair<BinaryId, IStorageObject>> EnumerateGreaterThanOrEqual(BinaryId key)
	{
		return from kv in base.ChildDictionary.EnumerateGreaterThanOrEqual(key)
			select new KeyValuePair<BinaryId, IStorageObject>(kv.Key, StorageObjectFromValueNode(kv.Value));
	}

	public IEnumerable<KeyValuePair<BinaryId, IStorageObject>> EnumerateLessThanOrEqual(BinaryId key)
	{
		return from kv in base.ChildDictionary.EnumerateLessThanOrEqual(key)
			select new KeyValuePair<BinaryId, IStorageObject>(kv.Key, StorageObjectFromValueNode(kv.Value));
	}

	private IStorageObject StorageObjectFromValueNode(DataElementGraphNode node)
	{
		if (!(node is IStorageObject result))
		{
			throw new ErrorExceptionTag(33560782u, ErrorValue.StreamGraphSchemaInvalid);
		}
		return result;
	}

	private void Add(BinaryId key, IStorageObject value, bool okIfExists)
	{
		if (!okIfExists && base.ChildDictionary.ContainsKey(key))
		{
			throw new ArgumentException("An element with the same key already exists");
		}
		base.ChildDictionary.Add(key, NodeFromStorageObject(value));
	}
}
