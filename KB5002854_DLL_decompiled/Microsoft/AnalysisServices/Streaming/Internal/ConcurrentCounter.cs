using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.Streaming.Internal;

internal class ConcurrentCounter<T> : ICollection<T>, IEnumerable<T>, IEnumerable
{
	private ConcurrentDictionary<T, int> innerDictionary;

	private object objLock;

	public int Count => innerDictionary.Count;

	bool ICollection<T>.IsReadOnly => ((ICollection<KeyValuePair<T, int>>)innerDictionary).IsReadOnly;

	public ConcurrentCounter()
	{
		innerDictionary = new ConcurrentDictionary<T, int>();
		objLock = new object();
	}

	void ICollection<T>.Add(T item)
	{
		((ICollection<KeyValuePair<T, byte>>)innerDictionary).Add(new KeyValuePair<T, byte>(item, 0));
	}

	public void Clear()
	{
		innerDictionary.Clear();
	}

	public bool Contains(T item)
	{
		return innerDictionary.ContainsKey(item);
	}

	void ICollection<T>.CopyTo(T[] array, int arrayIndex)
	{
		ToArray().CopyTo(array, arrayIndex);
	}

	public IEnumerator<T> GetEnumerator()
	{
		foreach (KeyValuePair<T, int> kvp in innerDictionary)
		{
			KeyValuePair<T, int> keyValuePair = kvp;
			yield return keyValuePair.Key;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public bool Remove(T item)
	{
		int value;
		return innerDictionary.TryRemove(item, out value);
	}

	public bool TryAdd(T item)
	{
		return innerDictionary.TryAdd(item, 1);
	}

	public T[] ToArray()
	{
		return (from kvp in innerDictionary.ToArray()
			select kvp.Key).ToArray();
	}

	public bool IncrementCounter(T item)
	{
		lock (objLock)
		{
			if (innerDictionary.TryGetValue(item, out var value))
			{
				return innerDictionary.TryUpdate(item, value + 1, value);
			}
			return TryAdd(item);
		}
	}

	public bool DecrementCounter(T item)
	{
		lock (objLock)
		{
			if (innerDictionary.TryGetValue(item, out var value))
			{
				int value2;
				if (value == 1)
				{
					return innerDictionary.TryRemove(item, out value2);
				}
				return innerDictionary.TryUpdate(item, value - 1, value);
			}
			throw new ArgumentException("No such item exists");
		}
	}
}
