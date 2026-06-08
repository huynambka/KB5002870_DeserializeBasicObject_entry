using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class DeferredList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	public delegate IEnumerable<T> ListProviderDelegate();

	private ListProviderDelegate listProvider;

	private IList<T> list;

	T IList<T>.this[int index]
	{
		get
		{
			initialize();
			return list[index];
		}
		set
		{
			initialize();
			list[index] = value;
		}
	}

	int ICollection<T>.Count
	{
		get
		{
			initialize();
			return list.Count;
		}
	}

	bool ICollection<T>.IsReadOnly
	{
		get
		{
			initialize();
			return list.IsReadOnly;
		}
	}

	public DeferredList(ListProviderDelegate provider)
	{
		if (provider == null)
		{
			throw new ArgumentNullException("provider");
		}
		listProvider = provider;
	}

	private void initialize()
	{
		if (list == null)
		{
			list = new List<T>(listProvider());
		}
	}

	int IList<T>.IndexOf(T item)
	{
		initialize();
		return list.IndexOf(item);
	}

	void IList<T>.Insert(int index, T item)
	{
		initialize();
		list.Insert(index, item);
	}

	void IList<T>.RemoveAt(int index)
	{
		initialize();
		list.RemoveAt(index);
	}

	void ICollection<T>.Add(T item)
	{
		initialize();
		list.Add(item);
	}

	void ICollection<T>.Clear()
	{
		initialize();
		list.Clear();
	}

	bool ICollection<T>.Contains(T item)
	{
		initialize();
		return list.Contains(item);
	}

	void ICollection<T>.CopyTo(T[] array, int arrayIndex)
	{
		initialize();
		list.CopyTo(array, arrayIndex);
	}

	bool ICollection<T>.Remove(T item)
	{
		initialize();
		return list.Remove(item);
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		initialize();
		return list.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		initialize();
		return list.GetEnumerator();
	}
}
