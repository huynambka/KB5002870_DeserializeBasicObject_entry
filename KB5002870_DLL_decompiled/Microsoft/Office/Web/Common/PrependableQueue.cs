using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common;

public class PrependableQueue<T> : IEnumerable<T>, IEnumerable, ICollection
{
	private readonly LinkedList<T> _data;

	private readonly object _lock = new object();

	public int Count => _data.Count;

	public object SyncRoot => this;

	public bool IsSynchronized => true;

	public PrependableQueue()
	{
		_data = new LinkedList<T>();
	}

	public PrependableQueue(IEnumerable<T> collection)
	{
		_data = new LinkedList<T>(collection);
	}

	public void Enqueue(T item)
	{
		lock (_lock)
		{
			_data.AddLast(item);
		}
	}

	public T Dequeue()
	{
		lock (_lock)
		{
			LinkedListNode<T> obj = _data.First ?? throw new InvalidOperationException("Queue is empty");
			_data.RemoveFirst();
			return obj.Value;
		}
	}

	public void Prequeue(T item)
	{
		lock (_lock)
		{
			_data.AddFirst(item);
		}
	}

	public void Clear()
	{
		lock (_lock)
		{
			_data.Clear();
		}
	}

	public IEnumerator<T> GetEnumerator()
	{
		return _data.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _data.GetEnumerator();
	}

	void ICollection.CopyTo(Array array, int index)
	{
		lock (_lock)
		{
			((ICollection)_data).CopyTo(array, index);
		}
	}

	public void CopyTo(T[] array, int index)
	{
		lock (_lock)
		{
			_data.CopyTo(array, index);
		}
	}
}
