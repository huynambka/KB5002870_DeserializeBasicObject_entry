using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.Streaming.Internal;

internal class ConcurrentSet<T> : ICollection<T>, IEnumerable<T>, IEnumerable
{
	private ConcurrentDictionary<T, byte> innerDictionary;

	public int Count => innerDictionary.Count;

	bool ICollection<T>.IsReadOnly => ((ICollection<KeyValuePair<T, byte>>)innerDictionary).IsReadOnly;

	private event EventHandler<ItemRemovedEventArgs<T>> itemRemoved;

	public event EventHandler<ItemRemovedEventArgs<T>> ItemRemoved
	{
		add
		{
			itemRemoved += value;
		}
		remove
		{
			itemRemoved -= value;
		}
	}

	public ConcurrentSet()
	{
		innerDictionary = new ConcurrentDictionary<T, byte>();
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
		foreach (KeyValuePair<T, byte> kvp in innerDictionary)
		{
			KeyValuePair<T, byte> keyValuePair = kvp;
			yield return keyValuePair.Key;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public bool Remove(T item)
	{
		byte value;
		bool result = innerDictionary.TryRemove(item, out value);
		OnItemRemoved(item);
		return result;
	}

	public bool TryAdd(T item)
	{
		return innerDictionary.TryAdd(item, 0);
	}

	public T[] ToArray()
	{
		return (from kvp in innerDictionary.ToArray()
			select kvp.Key).ToArray();
	}

	private void OnItemRemoved(T item)
	{
		if (this.itemRemoved != null)
		{
			this.itemRemoved(this, new ItemRemovedEventArgs<T>(item));
		}
	}
}
