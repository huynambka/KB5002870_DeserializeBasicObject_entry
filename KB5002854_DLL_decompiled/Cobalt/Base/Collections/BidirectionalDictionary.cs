using System.Collections.Generic;

namespace Cobalt.Base.Collections;

public class BidirectionalDictionary<TKey, TValue>
{
	private readonly Dictionary<TKey, TValue> _keyToNode;

	private readonly Dictionary<TValue, TKey> _nodeToKey;

	public int Count => _keyToNode.Count;

	public IEnumerable<TValue> Nodes => _keyToNode.Values;

	public TValue this[TKey key]
	{
		get
		{
			return _keyToNode[key];
		}
		set
		{
			_keyToNode[key] = value;
			_nodeToKey[value] = key;
		}
	}

	public TKey this[TValue node]
	{
		get
		{
			return _nodeToKey[node];
		}
		set
		{
			_keyToNode[value] = node;
			_nodeToKey[node] = value;
		}
	}

	public BidirectionalDictionary()
	{
		_keyToNode = new Dictionary<TKey, TValue>();
		_nodeToKey = new Dictionary<TValue, TKey>();
	}

	public bool ContainsKey(TKey key)
	{
		return _keyToNode.ContainsKey(key);
	}

	public bool TryGetValue(TKey key, out TValue node)
	{
		return _keyToNode.TryGetValue(key, out node);
	}

	public bool TryGetValue(TValue value, out TKey key)
	{
		return _nodeToKey.TryGetValue(value, out key);
	}

	public void Add(TKey key, TValue node)
	{
		_keyToNode.Add(key, node);
		_nodeToKey.Add(node, key);
	}

	public bool Remove(TKey key)
	{
		if (!_keyToNode.TryGetValue(key, out var value))
		{
			return false;
		}
		_keyToNode.Remove(key);
		_nodeToKey.Remove(value);
		return true;
	}
}
