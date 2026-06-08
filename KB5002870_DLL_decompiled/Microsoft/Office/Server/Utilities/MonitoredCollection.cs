using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Utilities;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(MonitoredCollection<>.CollectionDebugView))]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class MonitoredCollection<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	private sealed class CollectionDebugView
	{
		private MonitoredCollection<T> collection;

		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items => collection.ToArray();

		public CollectionDebugView(MonitoredCollection<T> collection)
		{
			this.collection = collection;
		}
	}

	private readonly IMonitoredCollectionOwner<T> owner;

	public T this[int index]
	{
		get
		{
			return owner.InternalList[index];
		}
		set
		{
			IList<T> internalList = owner.InternalList;
			if (!object.ReferenceEquals(internalList[index], value))
			{
				owner.OnMonitoredCollectionValidateItem(internalList, value);
				owner.InternalList[index] = value;
				owner.OnMonitoredCollectionChanged(internalList);
			}
		}
	}

	public int Count => owner.InternalList.Count;

	public bool IsReadOnly => owner.InternalList.IsReadOnly;

	internal MonitoredCollection(IMonitoredCollectionOwner<T> owner)
	{
		this.owner = owner;
	}

	public int IndexOf(T item)
	{
		return owner.InternalList.IndexOf(item);
	}

	public void Insert(int index, T item)
	{
		IList<T> internalList = owner.InternalList;
		owner.OnMonitoredCollectionValidateItem(internalList, item);
		internalList.Insert(index, item);
		owner.OnMonitoredCollectionChanged(internalList);
	}

	public void RemoveAt(int index)
	{
		IList<T> internalList = owner.InternalList;
		internalList.RemoveAt(index);
		owner.OnMonitoredCollectionChanged(internalList);
	}

	public void Add(T item)
	{
		IList<T> internalList = owner.InternalList;
		owner.OnMonitoredCollectionValidateItem(internalList, item);
		internalList.Add(item);
		owner.OnMonitoredCollectionChanged(internalList);
	}

	public void Clear()
	{
		IList<T> internalList = owner.InternalList;
		internalList.Clear();
		owner.OnMonitoredCollectionChanged(internalList);
	}

	public bool Contains(T item)
	{
		return owner.InternalList.Contains(item);
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		owner.InternalList.CopyTo(array, arrayIndex);
	}

	public bool Remove(T item)
	{
		IList<T> internalList = owner.InternalList;
		bool flag = internalList.Remove(item);
		if (flag)
		{
			owner.OnMonitoredCollectionChanged(internalList);
		}
		return flag;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return owner.InternalList.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable)owner.InternalList).GetEnumerator();
	}
}
