using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Linq;

[DataContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LookupList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, ICloneable, IBaseLookupList
{
	private List<T> list;

	[DataMember]
	private List<T> List
	{
		get
		{
			if (list == null)
			{
				list = new List<T>();
			}
			return list;
		}
	}

	public T this[int index]
	{
		get
		{
			return List[index];
		}
		set
		{
			if (this.OnChanging != null)
			{
				this.OnChanging(this, null);
			}
			List[index] = value;
			if (this.OnChanged != null)
			{
				this.OnChanged(this, null);
			}
		}
	}

	public int Count => List.Count;

	bool ICollection<T>.IsReadOnly
	{
		get
		{
			ULS.SendTraceTag(6875297u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Not supported LookupList<T>.IsReadOnly");
			throw new NotImplementedException();
		}
	}

	public event EventHandler OnChanged;

	public event EventHandler OnChanging;

	public void Assign(IEnumerable<T> items)
	{
		Assign(items, fireEvents: true);
	}

	internal void Assign(IEnumerable<T> items, bool fireEvents)
	{
		if (fireEvents && this.OnChanging != null)
		{
			this.OnChanging(this, null);
		}
		List.Clear();
		if (items != null)
		{
			List.AddRange(items);
		}
		if (fireEvents && this.OnChanged != null)
		{
			this.OnChanged(this, null);
		}
	}

	public int IndexOf(T item)
	{
		return List.IndexOf(item);
	}

	public void Insert(int index, T item)
	{
		Insert(index, item, fireEvents: true);
	}

	internal void Insert(int index, T item, bool fireEvents)
	{
		if (fireEvents && this.OnChanging != null)
		{
			this.OnChanging(this, null);
		}
		List.Insert(index, item);
		if (fireEvents && this.OnChanged != null)
		{
			this.OnChanged(this, null);
		}
	}

	public void RemoveAt(int index)
	{
		RemoveAt(index, fireEvents: true);
	}

	internal void RemoveAt(int index, bool fireEvents)
	{
		if (fireEvents && this.OnChanging != null)
		{
			this.OnChanging(this, null);
		}
		List.RemoveAt(index);
		if (fireEvents && this.OnChanged != null)
		{
			this.OnChanged(this, null);
		}
	}

	public void Add(T item)
	{
		Add(item, fireEvents: true);
	}

	internal void Add(T item, bool fireEvents)
	{
		Insert(List.Count, item, fireEvents);
	}

	public bool Remove(T item)
	{
		return Remove(item, fireEvents: true);
	}

	internal bool Remove(T item, bool fireEvents)
	{
		int num = List.IndexOf(item);
		if (-1 == num)
		{
			return false;
		}
		RemoveAt(num, fireEvents);
		return true;
	}

	public void Clear()
	{
		if (this.OnChanging != null)
		{
			this.OnChanging(this, null);
		}
		List.Clear();
		if (this.OnChanged != null)
		{
			this.OnChanged(this, null);
		}
	}

	public bool Contains(T item)
	{
		return List.Contains(item);
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		List.CopyTo(array, arrayIndex);
	}

	public IEnumerator<T> GetEnumerator()
	{
		return List.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return List.GetEnumerator();
	}

	public object Clone()
	{
		LookupList<T> lookupList = new LookupList<T>();
		lookupList.List.AddRange(List);
		return lookupList;
	}

	bool IBaseLookupList.RemoveUntypedItem(object item, bool fireEvents)
	{
		return Remove((T)item, fireEvents);
	}

	IEnumerable<object> IBaseLookupList.GetUntypedItems()
	{
		return List.AsEnumerable<object>();
	}

	void IBaseLookupList.SetUntypedItems(IEnumerable<object> items, bool fireEvents)
	{
		Assign(items?.Cast<T>(), fireEvents);
	}

	void IBaseLookupList.AddUntypedItem(object item, bool fireEvents)
	{
		Add((T)item, fireEvents);
	}
}
