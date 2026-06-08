using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure.Collections;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ReadOnlyCollection<T> : MarshalByRefObject, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
{
	private IList<T> list;

	public int Count => list.Count;

	public T this[int index] => list[index];

	public ReadOnlyCollection()
	{
		list = new List<T>(5);
	}

	public ReadOnlyCollection(int size)
	{
		list = new List<T>(size);
	}

	internal void Add(T t)
	{
		list.Add(t);
	}

	internal void Clear()
	{
		list.Clear();
	}

	public bool Contains(T item)
	{
		return list.Contains(item);
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		list.CopyTo(array, arrayIndex);
	}

	public IEnumerator<T> GetEnumerator()
	{
		return list.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable)list).GetEnumerator();
	}
}
