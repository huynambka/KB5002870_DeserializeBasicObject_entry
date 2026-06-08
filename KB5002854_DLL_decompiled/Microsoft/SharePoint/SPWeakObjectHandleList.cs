using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPWeakObjectHandleList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IDisposable where T : class
{
	private List<SPObjectHandle> m_HandleList;

	public int Count => m_HandleList.Count;

	public bool IsReadOnly => false;

	public T this[int index]
	{
		get
		{
			return (T)m_HandleList[index].TrackedObject;
		}
		set
		{
			m_HandleList[index].Free();
			m_HandleList[index] = CreateHandle(value);
		}
	}

	private SPObjectHandle CreateHandle(T item)
	{
		return CreateHandle(item, null, Guid.NewGuid());
	}

	private SPObjectHandle CreateHandle(T item, string stackTrace, Guid objectId)
	{
		return new SPObjectHandle(item, GCHandleType.Weak, (string.IsNullOrEmpty(stackTrace) && SPRequest.s_CollectStackTraceOnCreate) ? SPUtility.StackTraceString(0) : stackTrace, objectId);
	}

	public SPWeakObjectHandleList()
	{
		m_HandleList = new List<SPObjectHandle>();
	}

	public SPWeakObjectHandleList(SPWeakObjectHandleList<T> list)
	{
		m_HandleList = new List<SPObjectHandle>(list.m_HandleList.Count);
		foreach (SPObjectHandle handle in list.m_HandleList)
		{
			m_HandleList.Add(handle);
		}
	}

	public SPWeakObjectHandleList(ICollection<T> list)
	{
		m_HandleList = new List<SPObjectHandle>();
		foreach (T item in list)
		{
			Add(item);
		}
	}

	public void Dispose()
	{
		Clear();
	}

	public IEnumerator<T> GetEnumerator()
	{
		for (int i = 0; i < m_HandleList.Count; i++)
		{
			T item = (T)m_HandleList[i].TrackedObject;
			if (item != null)
			{
				yield return item;
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(T item)
	{
		m_HandleList.Add(CreateHandle(item));
	}

	public void Clear()
	{
		foreach (SPObjectHandle handle in m_HandleList)
		{
			handle.Free();
		}
		m_HandleList.Clear();
	}

	public bool Contains(T item)
	{
		using (IEnumerator<T> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				T current = enumerator.Current;
				if (object.Equals(current, item))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		for (int i = 0; i < m_HandleList.Count; i++)
		{
			array[arrayIndex + i] = this[i];
		}
	}

	public bool Remove(T item)
	{
		int num = IndexOf(item);
		if (num >= 0)
		{
			RemoveAt(num);
			return true;
		}
		return false;
	}

	public int IndexOf(T item)
	{
		for (int i = 0; i < m_HandleList.Count; i++)
		{
			if (object.Equals(item, m_HandleList[i].TrackedObject))
			{
				return i;
			}
		}
		return -1;
	}

	public void Insert(int index, T item)
	{
		m_HandleList.Insert(index, CreateHandle(item));
	}

	public void RemoveAt(int index)
	{
		m_HandleList[index].Free();
		m_HandleList.RemoveAt(index);
	}
}
