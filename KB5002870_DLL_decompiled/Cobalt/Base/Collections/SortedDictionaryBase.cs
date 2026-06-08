using System.Collections;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

public abstract class SortedDictionaryBase<TKey, TValue> : ISortedDictionary<TKey, TValue>, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	public abstract int Count { get; }

	public virtual bool IsReadOnly => false;

	public TValue this[TKey key]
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

	public abstract ICollection<TKey> Keys { get; }

	public abstract ICollection<TValue> Values { get; }

	public abstract IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(KeyValuePair<TKey, TValue> item)
	{
		Add(item.Key, item.Value);
	}

	public abstract void Clear();

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		if (!TryGetValue(item.Key, out var value))
		{
			return false;
		}
		return EqualityComparer<TValue>.Default.Equals(value, item.Value);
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
		if (!Contains(item))
		{
			return false;
		}
		Remove(item.Key);
		return true;
	}

	public abstract bool ContainsKey(TKey key);

	public void Add(TKey key, TValue value)
	{
		Add(key, value, okIfExists: false);
	}

	public abstract bool Remove(TKey key);

	public abstract bool TryGetValue(TKey key, out TValue value);

	public abstract KeyValuePair<TKey, TValue> GetAtIndex(int index);

	public abstract void SetAtIndex(int index, TValue value);

	public abstract int IndexOfKey(TKey key);

	public abstract IEnumerable<KeyValuePair<TKey, TValue>> EnumerateGreaterThanOrEqual(TKey key);

	public abstract IEnumerable<KeyValuePair<TKey, TValue>> EnumerateLessThanOrEqual(TKey key);

	public abstract void Add(TKey key, TValue value, bool okIfExists);
}
