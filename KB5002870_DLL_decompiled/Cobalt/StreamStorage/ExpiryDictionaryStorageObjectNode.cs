using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;

namespace Cobalt.StreamStorage;

public class ExpiryDictionaryStorageObjectNode : StorageObjectNode, IExpiryDictionaryStorageObject, IStorageObject, ISortedDictionary<BinaryId, ExpiryDictionaryValue>, IDictionary<BinaryId, ExpiryDictionaryValue>, ICollection<KeyValuePair<BinaryId, ExpiryDictionaryValue>>, IEnumerable<KeyValuePair<BinaryId, ExpiryDictionaryValue>>, IEnumerable
{
	private static readonly BinaryId KeyIndexNodeId = new BinaryId(BitConverter.GetBytes(1));

	private static readonly BinaryId TimeIndexNodeId = new BinaryId(BitConverter.GetBytes(2));

	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 36u);

	public int Count
	{
		get
		{
			if (KeyIndexNode == null)
			{
				return 0;
			}
			return KeyIndexNode.ChildDictionary.CountOfChildren;
		}
	}

	public bool IsReadOnly => false;

	ExpiryDictionaryValue IDictionary<BinaryId, ExpiryDictionaryValue>.this[BinaryId key]
	{
		get
		{
			if (!TryGet(key, out var node))
			{
				throw new KeyNotFoundException();
			}
			return node.ExpiryDictionaryValue;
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
			if (KeyIndexNode == null)
			{
				return new BinaryId[0];
			}
			return KeyIndexNode.ChildDictionary.Keys;
		}
	}

	public ICollection<ExpiryDictionaryValue> Values
	{
		get
		{
			if (KeyIndexNode == null)
			{
				return new ExpiryDictionaryValue[0];
			}
			return KeyIndexNode.ChildDictionary.Values.SelectCollection((DataElementGraphNode x) => ((ExpiryDictionaryValueNode)x).ExpiryDictionaryValue);
		}
	}

	public IEnumerable<KeyValuePair<BinaryId, ExpiryDictionaryValue>> TimeOrder
	{
		get
		{
			if (TimeIndexNode == null)
			{
				yield break;
			}
			foreach (ExpiryDictionaryValueNode child in TimeIndexNode.ChildDictionary.Values.OfType<ExpiryDictionaryValueNode>())
			{
				yield return new KeyValuePair<BinaryId, ExpiryDictionaryValue>(child.Key, child.ExpiryDictionaryValue);
			}
		}
	}

	public ExpiryDictionaryKeyIndexNode KeyIndexNode => base.ChildDictionary.GetChild<ExpiryDictionaryKeyIndexNode>(KeyIndexNodeId, onlyIfLoaded: false, nullIfNotExist: true);

	public ExpiryDictionaryTimeIndexNode TimeIndexNode => base.ChildDictionary.GetChild<ExpiryDictionaryTimeIndexNode>(TimeIndexNodeId, onlyIfLoaded: false, nullIfNotExist: true);

	public static void Register()
	{
		IndexNode.Register(new DataElementGraphNodeType(IdSpace.Core, 36u), (DataElementGraphNodeId id, IndexNodeMetadata metadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges) => new ExpiryDictionaryStorageObjectNode(id, metadata, edges));
	}

	public ExpiryDictionaryStorageObjectNode(DataElementGraphUpdate update)
		: base(update)
	{
	}

	public ExpiryDictionaryStorageObjectNode(DataElementGraphNodeId id, IndexNodeMetadata metadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges)
		: base(id, metadata, edges)
	{
	}

	public ExpiryDictionaryStorageObjectNode(DataElementGraphNodeId id, IndexNodeEdges edges, int refCount = 0)
		: base(id, edges, refCount)
	{
	}

	public ExpiryDictionaryStorageObjectNode(DataElementGraphNodeId id, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges, int refCount = 0)
		: base(id, edges, refCount)
	{
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
	}

	public IEnumerator<KeyValuePair<BinaryId, ExpiryDictionaryValue>> GetEnumerator()
	{
		if (TimeIndexNode == null)
		{
			yield break;
		}
		foreach (ExpiryDictionaryValueNode child in KeyIndexNode.ChildDictionary.Values.OfType<ExpiryDictionaryValueNode>())
		{
			yield return new KeyValuePair<BinaryId, ExpiryDictionaryValue>(child.Key, child.ExpiryDictionaryValue);
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(KeyValuePair<BinaryId, ExpiryDictionaryValue> item)
	{
		Add(item.Key, item.Value);
	}

	public void Clear()
	{
		if (KeyIndexNode != null)
		{
			KeyIndexNode.ChildDictionary.Clear();
			TimeIndexNode.ChildDictionary.Clear();
		}
	}

	public bool Contains(KeyValuePair<BinaryId, ExpiryDictionaryValue> item)
	{
		if (!TryGetValue(item.Key, out var value))
		{
			return false;
		}
		return value == item.Value;
	}

	public void CopyTo(KeyValuePair<BinaryId, ExpiryDictionaryValue>[] array, int arrayIndex)
	{
		throw new NotImplementedException();
	}

	public bool Remove(KeyValuePair<BinaryId, ExpiryDictionaryValue> item)
	{
		if (!TryGetValue(item.Key, out var value))
		{
			return false;
		}
		if (value != item.Value)
		{
			return false;
		}
		return Remove(item.Key);
	}

	public bool ContainsKey(BinaryId key)
	{
		return KeyIndexNode.ChildDictionary.ContainsKey(key);
	}

	public void Add(BinaryId key, ExpiryDictionaryValue value)
	{
		Add(key, value, okIfExists: false);
	}

	public bool Remove(BinaryId key)
	{
		if (!TryGet(key, out var node))
		{
			return false;
		}
		if (!KeyIndexNode.ChildDictionary.Remove(key))
		{
			throw new ShipAssertFailedException();
		}
		if (!TimeIndexNode.ChildDictionary.Remove(node.Expiration.ToBinaryId))
		{
			throw new ErrorExceptionTag(33629142u, ErrorValue.StreamGraphExpiryDictionaryIndexInconsistent);
		}
		return true;
	}

	public bool TryGetValue(BinaryId key, out ExpiryDictionaryValue value)
	{
		if (!TryGet(key, out var node))
		{
			value = ExpiryDictionaryValue.Nil;
			return false;
		}
		value = node.ExpiryDictionaryValue;
		return true;
	}

	public KeyValuePair<BinaryId, ExpiryDictionaryValue> GetAtIndex(int index)
	{
		throw new NotImplementedException();
	}

	public void SetAtIndex(int index, ExpiryDictionaryValue value)
	{
		throw new NotImplementedException();
	}

	public int IndexOfKey(BinaryId key)
	{
		return KeyIndexNode.ChildDictionary.IndexOfKey(key);
	}

	public IEnumerable<KeyValuePair<BinaryId, ExpiryDictionaryValue>> EnumerateGreaterThanOrEqual(BinaryId key)
	{
		return from kv in KeyIndexNode.ChildDictionary.EnumerateGreaterThanOrEqual(key)
			select new KeyValuePair<BinaryId, ExpiryDictionaryValue>(kv.Key, ExpiryDictionaryValueFromValueNode(kv.Value).ExpiryDictionaryValue);
	}

	public IEnumerable<KeyValuePair<BinaryId, ExpiryDictionaryValue>> EnumerateLessThanOrEqual(BinaryId key)
	{
		return from kv in KeyIndexNode.ChildDictionary.EnumerateLessThanOrEqual(key)
			select new KeyValuePair<BinaryId, ExpiryDictionaryValue>(kv.Key, ExpiryDictionaryValueFromValueNode(kv.Value).ExpiryDictionaryValue);
	}

	public void Purge(DateTime removeIfOlder)
	{
		if (TimeIndexNode == null)
		{
			return;
		}
		List<BinaryId> list = new List<BinaryId>();
		foreach (KeyValuePair<BinaryId, DataElementGraphNode> keyNodePair in TimeIndexNode.ChildDictionary.KeyNodePairs)
		{
			if (!(new DisambiguatedTime(keyNodePair.Key).DateTime >= removeIfOlder))
			{
				ExpiryDictionaryValueNode expiryDictionaryValueNode = (ExpiryDictionaryValueNode)keyNodePair.Value;
				list.Add(expiryDictionaryValueNode.Key);
				continue;
			}
			break;
		}
		foreach (BinaryId item in list)
		{
			Remove(item);
		}
	}

	public IEnumerable<ExpiryDictionaryValue> GetValuesAfter(DateTime dateTime)
	{
		if (TimeIndexNode == null)
		{
			return Enumerable.Empty<ExpiryDictionaryValue>();
		}
		return from x in TimeIndexNode.ChildDictionary.EnumerateGreaterThanOrEqual(new DisambiguatedTime(dateTime).ToBinaryId)
			select ExpiryDictionaryValueFromValueNode(x.Value).ExpiryDictionaryValue;
	}

	public IEnumerable<ExpiryDictionaryValue> GetValuesBefore(DateTime dateTime)
	{
		if (TimeIndexNode == null)
		{
			return Enumerable.Empty<ExpiryDictionaryValue>();
		}
		return from x in TimeIndexNode.ChildDictionary.EnumerateLessThanOrEqual(new DisambiguatedTime(dateTime).ToBinaryId)
			select ExpiryDictionaryValueFromValueNode(x.Value).ExpiryDictionaryValue;
	}

	public ExpiryDictionaryKeyIndexNode GetKeyIndexNodeEnsure()
	{
		ExpiryDictionaryKeyIndexNode expiryDictionaryKeyIndexNode = base.ChildDictionary.GetChild<ExpiryDictionaryKeyIndexNode>(KeyIndexNodeId, onlyIfLoaded: false, nullIfNotExist: true);
		if (expiryDictionaryKeyIndexNode == null)
		{
			expiryDictionaryKeyIndexNode = new ExpiryDictionaryKeyIndexNode(GetUpdateThrowIfNull());
			base.ChildDictionary[KeyIndexNodeId] = expiryDictionaryKeyIndexNode;
		}
		return expiryDictionaryKeyIndexNode;
	}

	public ExpiryDictionaryTimeIndexNode GetTimeIndexNodeEnsure()
	{
		ExpiryDictionaryTimeIndexNode expiryDictionaryTimeIndexNode = base.ChildDictionary.GetChild<ExpiryDictionaryTimeIndexNode>(TimeIndexNodeId, onlyIfLoaded: false, nullIfNotExist: true);
		if (expiryDictionaryTimeIndexNode == null)
		{
			expiryDictionaryTimeIndexNode = new ExpiryDictionaryTimeIndexNode(GetUpdateThrowIfNull());
			base.ChildDictionary[TimeIndexNodeId] = expiryDictionaryTimeIndexNode;
		}
		return expiryDictionaryTimeIndexNode;
	}

	private ExpiryDictionaryValueNode ExpiryDictionaryValueFromValueNode(DataElementGraphNode node)
	{
		if (!(node is ExpiryDictionaryValueNode result))
		{
			throw new ErrorExceptionTag(34968794u, ErrorValue.StreamGraphSchemaInvalid);
		}
		return result;
	}

	private bool TryGet(BinaryId key, out ExpiryDictionaryValueNode node)
	{
		if (KeyIndexNode == null)
		{
			node = null;
			return false;
		}
		if (!KeyIndexNode.ChildDictionary.TryGetValue(key, out var value))
		{
			node = null;
			return false;
		}
		node = ExpiryDictionaryValueFromValueNode(value);
		return true;
	}

	private void Add(BinaryId key, ExpiryDictionaryValue value, bool okIfExists)
	{
		ExpiryDictionaryKeyIndexNode keyIndexNodeEnsure = GetKeyIndexNodeEnsure();
		ExpiryDictionaryTimeIndexNode timeIndexNodeEnsure = GetTimeIndexNodeEnsure();
		if (!okIfExists && keyIndexNodeEnsure.ChildDictionary.ContainsKey(key))
		{
			throw new ArgumentException("An element with the same key already exists");
		}
		DisambiguatedTime expiration = new DisambiguatedTime(value.Time);
		if (timeIndexNodeEnsure.ChildDictionary.ContainsKey(expiration.ToBinaryId))
		{
			Random random = new Random();
			for (int i = 0; i < 100; i = checked(i + 1))
			{
				uint disambiguator = (uint)random.Next(int.MinValue, int.MaxValue);
				expiration = new DisambiguatedTime(value.Time, disambiguator);
				if (!timeIndexNodeEnsure.ChildDictionary.ContainsKey(expiration.ToBinaryId))
				{
					break;
				}
			}
		}
		ExpiryDictionaryValueNode expiryDictionaryValueNode = new ExpiryDictionaryValueNode(GetUpdateThrowIfNull());
		expiryDictionaryValueNode.Key = key;
		expiryDictionaryValueNode.Expiration = expiration;
		expiryDictionaryValueNode.ChildStorageObject = NodeFromStorageObject(value.Object);
		ExpiryDictionaryValueNode expiryDictionaryValueNode2 = expiryDictionaryValueNode;
		keyIndexNodeEnsure.ChildDictionary.Add(key, expiryDictionaryValueNode2);
		timeIndexNodeEnsure.ChildDictionary.Add(expiryDictionaryValueNode2.Expiration.ToBinaryId, expiryDictionaryValueNode2);
	}
}
