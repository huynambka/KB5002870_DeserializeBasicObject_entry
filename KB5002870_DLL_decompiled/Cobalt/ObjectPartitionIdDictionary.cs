using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Collections;

namespace Cobalt;

public class ObjectPartitionIdDictionary<TValue> : DictionaryBase<ObjectPartitionId, TValue>
{
	private readonly Dictionary<ObjectPartitionId, TValue> _dictionary = new Dictionary<ObjectPartitionId, TValue>();

	public override int Count => _dictionary.Count;

	public override TValue this[ObjectPartitionId key]
	{
		get
		{
			return _dictionary[key];
		}
		set
		{
			_dictionary[key] = value;
		}
	}

	public override ICollection<ObjectPartitionId> Keys => _dictionary.Keys;

	public override ICollection<TValue> Values => _dictionary.Values;

	public override IEnumerator<KeyValuePair<ObjectPartitionId, TValue>> GetEnumerator()
	{
		return _dictionary.GetEnumerator();
	}

	public override bool Contains(KeyValuePair<ObjectPartitionId, TValue> item)
	{
		return _dictionary.Contains(item);
	}

	public override bool ContainsKey(ObjectPartitionId key)
	{
		return _dictionary.ContainsKey(key);
	}

	public override void Add(ObjectPartitionId key, TValue value)
	{
		_dictionary.Add(key, value);
	}

	public override bool Remove(ObjectPartitionId key)
	{
		return _dictionary.Remove(key);
	}

	public override bool TryGetValue(ObjectPartitionId key, out TValue value)
	{
		return _dictionary.TryGetValue(key, out value);
	}
}
