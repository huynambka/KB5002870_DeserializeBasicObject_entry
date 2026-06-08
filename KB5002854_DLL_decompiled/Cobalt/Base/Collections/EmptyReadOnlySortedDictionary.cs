using System;
using System.Collections;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

public class EmptyReadOnlySortedDictionary<TKey, TValue> : ISortedDictionary<TKey, TValue>, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	public static readonly EmptyReadOnlySortedDictionary<TKey, TValue> Singleton = new EmptyReadOnlySortedDictionary<TKey, TValue>();

	public int Count => 0;

	public bool IsReadOnly => true;

	TValue IDictionary<TKey, TValue>.this[TKey key]
	{
		get
		{
			throw new KeyNotFoundException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public ICollection<TKey> Keys => new TKey[0];

	public ICollection<TValue> Values => new TValue[0];

	protected EmptyReadOnlySortedDictionary()
	{
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		yield break;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(KeyValuePair<TKey, TValue> item)
	{
		throw new NotSupportedException();
	}

	public void Clear()
	{
		throw new NotSupportedException();
	}

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		return false;
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		using IEnumerator<KeyValuePair<TKey, TValue>> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<TKey, TValue> current = enumerator.Current;
			array[checked(arrayIndex++)] = current;
		}
	}

	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		throw new NotSupportedException();
	}

	public bool ContainsKey(TKey key)
	{
		return false;
	}

	public void Add(TKey key, TValue value)
	{
		throw new NotSupportedException();
	}

	public bool Remove(TKey key)
	{
		throw new NotSupportedException();
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		value = default(TValue);
		return false;
	}

	public KeyValuePair<TKey, TValue> GetAtIndex(int index)
	{
		throw new ArgumentOutOfRangeException();
	}

	public void SetAtIndex(int index, TValue value)
	{
		throw new NotSupportedException();
	}

	public int IndexOfKey(TKey key)
	{
		throw new KeyNotFoundException();
	}

	public IEnumerable<KeyValuePair<TKey, TValue>> EnumerateGreaterThanOrEqual(TKey key)
	{
		yield break;
	}

	public IEnumerable<KeyValuePair<TKey, TValue>> EnumerateLessThanOrEqual(TKey key)
	{
		yield break;
	}
}
