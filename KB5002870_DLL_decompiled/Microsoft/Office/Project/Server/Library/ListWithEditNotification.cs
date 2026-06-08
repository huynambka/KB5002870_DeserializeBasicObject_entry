using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Library;

internal class ListWithEditNotification<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	private List<T> _baseList;

	public Action OnListEdited { get; set; }

	public T this[int index]
	{
		get
		{
			return _baseList[index];
		}
		set
		{
			_baseList[index] = value;
			TryFireNotification();
		}
	}

	public int Count => _baseList.Count;

	public bool IsReadOnly => false;

	public ListWithEditNotification()
	{
		_baseList = new List<T>();
	}

	public ListWithEditNotification(int cap)
	{
		_baseList = new List<T>(cap);
	}

	private void TryFireNotification()
	{
		if (OnListEdited != null)
		{
			OnListEdited();
		}
	}

	public virtual int IndexOf(T item)
	{
		return _baseList.IndexOf(item);
	}

	public void Insert(int index, T item)
	{
		_baseList.Insert(index, item);
		TryFireNotification();
	}

	public void RemoveAt(int index)
	{
		_baseList.RemoveAt(index);
		TryFireNotification();
	}

	public void Add(T item)
	{
		_baseList.Add(item);
		TryFireNotification();
	}

	public void Clear()
	{
		_baseList.Clear();
		TryFireNotification();
	}

	public bool Contains(T item)
	{
		return _baseList.Contains(item);
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		_baseList.CopyTo(array, arrayIndex);
	}

	public bool Remove(T item)
	{
		bool result = _baseList.Remove(item);
		TryFireNotification();
		return result;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return _baseList.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _baseList.GetEnumerator();
	}
}
