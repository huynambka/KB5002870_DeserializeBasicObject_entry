using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Cobalt.Base.Collections;

public class DictionaryDupeTracking<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	private readonly Dictionary<TKey, TValue> _dict = new Dictionary<TKey, TValue>();

	private readonly Dictionary<TKey, List<TValue>> _duplicateValues = new Dictionary<TKey, List<TValue>>();

	private readonly List<TValue> _values = new List<TValue>();

	public IEnumerable<TValue> ValuesIncludingDuplicates => Values.Concat(_duplicateValues.Values.SelectMany((List<TValue> x) => x));

	public IEnumerable<TValue> DuplicateValues => _duplicateValues.Values.SelectMany((List<TValue> x) => x);

	public IEnumerable<KeyValuePair<TKey, List<TValue>>> Duplicates => _duplicateValues;

	public IList<TValue> ValueList => _values;

	public int Count => _dict.Count;

	public bool IsReadOnly => false;

	public TValue this[TKey key]
	{
		get
		{
			return _dict[key];
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public ICollection<TKey> Keys => _dict.Keys;

	public ICollection<TValue> Values => _dict.Values;

	public IEnumerable<TValue> GetDuplicateValues(TKey key)
	{
		if (_duplicateValues.TryGetValue(key, out var value))
		{
			return value;
		}
		return Enumerable.Empty<TValue>();
	}

	public void AddDuplicateValues(TKey key, IEnumerable<TValue> values)
	{
		_duplicateValues.GetAddIfNot(key).AddRange(values);
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return _dict.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(KeyValuePair<TKey, TValue> item)
	{
		Add(item.Key, item.Value);
	}

	public void Clear()
	{
		_dict.Clear();
		_duplicateValues.Clear();
		_values.Clear();
	}

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		return _dict.Contains(item);
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		throw new NotSupportedException();
	}

	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		throw new NotSupportedException();
	}

	public bool ContainsKey(TKey key)
	{
		return _dict.ContainsKey(key);
	}

	public void Add(TKey key, TValue value)
	{
		if (ContainsKey(key))
		{
			_duplicateValues.GetAddIfNot(key).Add(value);
			return;
		}
		_dict.Add(key, value);
		_values.Add(value);
	}

	public bool Remove(TKey key)
	{
		throw new NotSupportedException();
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		return _dict.TryGetValue(key, out value);
	}
}
