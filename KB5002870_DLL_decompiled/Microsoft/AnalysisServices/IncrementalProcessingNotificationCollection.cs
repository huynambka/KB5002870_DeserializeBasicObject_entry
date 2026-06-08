using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("D795FE63-852D-48d4-82CB-0E44B83775D7")]
public sealed class IncrementalProcessingNotificationCollection : IList, ICollection, IEnumerable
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
			if (!(value is IncrementalProcessingNotification))
			{
				throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
			}
			items[index] = value;
		}
	}

	public int Count => items.Count;

	public IncrementalProcessingNotification this[int index]
	{
		get
		{
			return (IncrementalProcessingNotification)items[index];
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
		if (!(value is IncrementalProcessingNotification))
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
		if (value != null && value is IncrementalProcessingNotification)
		{
			return items.Contains(value);
		}
		return false;
	}

	int IList.IndexOf(object value)
	{
		if (value != null && value is IncrementalProcessingNotification)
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
		if (!(value is IncrementalProcessingNotification))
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
		if (value != null && value is IncrementalProcessingNotification)
		{
			items.Remove(value);
		}
	}

	public int Add(IncrementalProcessingNotification item)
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
		foreach (IncrementalProcessingNotification item in items)
		{
			Add(item);
		}
	}

	public void Insert(int index, IncrementalProcessingNotification item)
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

	public void Remove(IncrementalProcessingNotification item)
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

	public bool Contains(IncrementalProcessingNotification item)
	{
		if (item != null)
		{
			return items.Contains(item);
		}
		return false;
	}

	public int IndexOf(IncrementalProcessingNotification item)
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

	internal void CopyTo(IncrementalProcessingNotificationCollection col)
	{
		if (col == null)
		{
			throw new ArgumentNullException("col");
		}
		col.Clear();
		foreach (IncrementalProcessingNotification item in (IEnumerable)this)
		{
			col.Add((IncrementalProcessingNotification)item.Clone());
		}
	}
}
