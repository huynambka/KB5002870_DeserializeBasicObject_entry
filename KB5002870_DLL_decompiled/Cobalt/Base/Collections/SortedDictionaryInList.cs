using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Cobalt.Base.Collections;

public class SortedDictionaryInList<TKey, TValue> : ISortedDictionary<TKey, TValue>, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	private readonly SortedList<TKey, TValue> _sortedList;

	public int Count => _sortedList.Count;

	public bool IsReadOnly => false;

	public TValue this[TKey key]
	{
		get
		{
			return _sortedList[key];
		}
		set
		{
			_sortedList[key] = value;
		}
	}

	public ICollection<TKey> Keys => _sortedList.Keys;

	public ICollection<TValue> Values => _sortedList.Values;

	public SortedDictionaryInList(IEnumerable<KeyValuePair<TKey, TValue>> values = null)
	{
		_sortedList = new SortedList<TKey, TValue>();
		foreach (KeyValuePair<TKey, TValue> item in values ?? Enumerable.Empty<KeyValuePair<TKey, TValue>>())
		{
			_sortedList.Add(item.Key, item.Value);
		}
	}

	public SortedDictionaryInList(KeyValuePair<TKey, TValue> kv)
		: this(kv.Key, kv.Value)
	{
	}

	public SortedDictionaryInList(TKey key, TValue value)
	{
		_sortedList = new SortedList<TKey, TValue>(1) { { key, value } };
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return _sortedList.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable)_sortedList).GetEnumerator();
	}

	public void Add(KeyValuePair<TKey, TValue> item)
	{
		_sortedList.Add(item.Key, item.Value);
	}

	public void Clear()
	{
		_sortedList.Clear();
	}

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		return _sortedList.Contains(item);
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		throw new NotImplementedException();
	}

	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		throw new NotSupportedException();
	}

	public bool ContainsKey(TKey key)
	{
		return _sortedList.ContainsKey(key);
	}

	public void Add(TKey key, TValue value)
	{
		_sortedList.Add(key, value);
	}

	public bool Remove(TKey key)
	{
		return _sortedList.Remove(key);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		return _sortedList.TryGetValue(key, out value);
	}

	public KeyValuePair<TKey, TValue> GetAtIndex(int index)
	{
		return new KeyValuePair<TKey, TValue>(_sortedList.Keys[index], _sortedList.Values[index]);
	}

	public void SetAtIndex(int index, TValue value)
	{
		_sortedList.Values[index] = value;
	}

	public int IndexOfKey(TKey key)
	{
		return _sortedList.IndexOfKey(key);
	}

	public IEnumerable<KeyValuePair<TKey, TValue>> EnumerateGreaterThanOrEqual(TKey key)
	{
		int index = _sortedList.Keys.BinarySearch(key);
		if (index < 0)
		{
			index = ~index;
		}
		for (; index < Count; index = checked(index + 1))
		{
			yield return new KeyValuePair<TKey, TValue>(_sortedList.Keys[index], _sortedList.Values[index]);
		}
	}

	public IEnumerable<KeyValuePair<TKey, TValue>> EnumerateLessThanOrEqual(TKey key)
	{
		int index = _sortedList.Keys.BinarySearch(key);
		checked
		{
			if (index < 0)
			{
				index = ~index;
				index--;
			}
			while (index >= 0)
			{
				yield return new KeyValuePair<TKey, TValue>(_sortedList.Keys[index], _sortedList.Values[index]);
				index--;
			}
		}
	}
}
