using System;
using System.Collections;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

public abstract class DictionaryBase<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	public abstract int Count { get; }

	public virtual bool IsReadOnly => true;

	public abstract TValue this[TKey key] { get; set; }

	public abstract ICollection<TKey> Keys { get; }

	public abstract ICollection<TValue> Values { get; }

	public abstract IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public virtual void Add(KeyValuePair<TKey, TValue> item)
	{
		throw new NotSupportedException("Collection is R/O");
	}

	public virtual void Clear()
	{
		throw new NotSupportedException("Collection is R/O");
	}

	public virtual bool Contains(KeyValuePair<TKey, TValue> item)
	{
		if (!TryGetValue(item.Key, out var value))
		{
			return false;
		}
		return EqualityComparer<TValue>.Default.Equals(value, item.Value);
	}

	public virtual void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		throw new NotImplementedException();
	}

	public virtual bool Remove(KeyValuePair<TKey, TValue> item)
	{
		throw new NotSupportedException("Collection is R/O");
	}

	public abstract bool ContainsKey(TKey key);

	public virtual void Add(TKey key, TValue value)
	{
		throw new NotSupportedException("Collection is R/O");
	}

	public virtual bool Remove(TKey key)
	{
		throw new NotSupportedException("Collection is R/O");
	}

	public abstract bool TryGetValue(TKey key, out TValue value);
}
