using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("BDC224CD-8541-41fb-B457-B90BC60F9AE4")]
public sealed class QueryNotificationCollection : IList, ICollection, IEnumerable
{
	private ArrayList items = new ArrayList();

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => this;

	bool IList.IsFixedSize => false;

	bool IList.IsReadOnly => false;

	object IList.this[int index]
	{
		get
		{
			return items[index];
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value", SR.Collections_CannotAddANullItem);
			}
			if (!(value is QueryNotification))
			{
				throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
			}
			items[index] = value;
		}
	}

	public int Count => items.Count;

	public QueryNotification this[int index]
	{
		get
		{
			return (QueryNotification)items[index];
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value", SR.Collections_CannotAddANullItem);
			}
			items[index] = value;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return items.GetEnumerator();
	}

	int IList.Add(object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value", SR.Collections_CannotAddANullItem);
		}
		if (!(value is QueryNotification))
		{
			throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
		}
		if (items.Contains(value))
		{
			throw new ArgumentException(SR.Collections_ItemAlreadyExists, "value");
		}
		return items.Add(value);
	}

	bool IList.Contains(object value)
	{
		if (value != null && value is QueryNotification)
		{
			return items.Contains(value);
		}
		return false;
	}

	int IList.IndexOf(object value)
	{
		if (value != null && value is QueryNotification)
		{
			return items.IndexOf(value);
		}
		return -1;
	}

	void IList.Insert(int index, object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value", SR.Collections_CannotAddANullItem);
		}
		if (!(value is QueryNotification))
		{
			throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
		}
		if (items.Contains(value))
		{
			throw new ArgumentException(SR.Collections_ItemAlreadyExists, "value");
		}
		items.Insert(index, value);
	}

	void IList.Remove(object value)
	{
		if (value != null && value is QueryNotification)
		{
			items.Remove(value);
		}
	}

	public int Add(QueryNotification item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item", SR.Collections_CannotAddANullItem);
		}
		if (items.Contains(item))
		{
			throw new ArgumentException(SR.Collections_ItemAlreadyExists, "item");
		}
		return items.Add(item);
	}

	public void AddRange(ICollection items)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		foreach (QueryNotification item in items)
		{
			Add(item);
		}
	}

	public void Insert(int index, QueryNotification item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item", SR.Collections_CannotAddANullItem);
		}
		if (items.Contains(item))
		{
			throw new ArgumentException(SR.Collections_ItemAlreadyExists, "item");
		}
		items.Insert(index, item);
	}

	public void Remove(QueryNotification item)
	{
		if (item != null)
		{
			items.Remove(item);
		}
	}

	public void RemoveAt(int index)
	{
		items.RemoveAt(index);
	}

	public void Clear()
	{
		items.Clear();
	}

	public bool Contains(QueryNotification item)
	{
		if (item != null)
		{
			return items.Contains(item);
		}
		return false;
	}

	public int IndexOf(QueryNotification item)
	{
		if (item != null)
		{
			return items.IndexOf(item);
		}
		return -1;
	}

	public void CopyTo(Array array, int index)
	{
		items.CopyTo(array, index);
	}

	internal void CopyTo(QueryNotificationCollection col)
	{
		if (col == null)
		{
			throw new ArgumentNullException("col");
		}
		col.Clear();
		foreach (QueryNotification item in (IEnumerable)this)
		{
			col.Add(item.Clone());
		}
	}
}
