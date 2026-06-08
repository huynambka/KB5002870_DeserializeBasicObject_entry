using System;
using System.Collections;
using System.Data.OleDb;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("289E8AED-7BE3-4220-B096-5FF2E81986A7")]
public sealed class DataItemCollection : IList, ICollection, IEnumerable
{
	internal ModelComponent parent;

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
			if (!(value is DataItem value2))
			{
				throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
			}
			this[index] = value2;
		}
	}

	public int Count => items.Count;

	public DataItem this[int index]
	{
		get
		{
			return (DataItem)items[index];
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			DataItem.ChangeValue(this, (DataItem)items[index], value);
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
		if (!(value is DataItem item))
		{
			throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
		}
		return Add(item);
	}

	bool IList.Contains(object value)
	{
		if (value is DataItem item)
		{
			return Contains(item);
		}
		return false;
	}

	int IList.IndexOf(object value)
	{
		DataItem item = value as DataItem;
		if (value != null)
		{
			return IndexOf(item);
		}
		return -1;
	}

	void IList.Insert(int index, object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value", SR.Collections_CannotAddANullItem);
		}
		if (!(value is DataItem item))
		{
			throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
		}
		Insert(index, item);
	}

	void IList.Remove(object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value", SR.Collections_RemoveNullObject(typeof(DataItemCollection).Name));
		}
		if (!(value is DataItem item))
		{
			throw new ArgumentException(SR.Collections_RemoveObjectOfInvalidType(typeof(DataItemCollection).Name, value.GetType().Name));
		}
		Remove(item);
	}

	internal DataItemCollection(ModelComponent parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		this.parent = parent;
	}

	public int Add(DataItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item", SR.Collections_CannotAddANullItem);
		}
		DataItem.ChangeValue(this, null, item);
		return items.Add(item);
	}

	public DataItem Add(string tableName, string columnName)
	{
		DataItem dataItem = new DataItem(tableName, columnName);
		Add(dataItem);
		return dataItem;
	}

	public DataItem Add(string tableName, string columnName, OleDbType dataType)
	{
		DataItem dataItem = new DataItem(tableName, columnName, dataType);
		Add(dataItem);
		return dataItem;
	}

	public DataItem Add(string tableName, string columnName, OleDbType dataType, int dataSize)
	{
		DataItem dataItem = new DataItem(tableName, columnName, dataType, dataSize);
		Add(dataItem);
		return dataItem;
	}

	public void Insert(int index, DataItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item", SR.Collections_CannotAddANullItem);
		}
		if (index < 0 || index > items.Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		DataItem.ChangeValue(this, null, item);
		items.Insert(index, item);
	}

	public void Remove(DataItem item)
	{
		if (!Contains(item))
		{
			throw new InvalidOperationException(SR.Collections_RemoveInexistentObject(typeof(DataItemCollection).Name));
		}
		DataItem.ChangeValue(this, item, null);
		items.Remove(item);
	}

	public void RemoveAt(int index)
	{
		DataItem.ChangeValue(this, this[index], null);
		items.RemoveAt(index);
	}

	public void Clear()
	{
		int i = 0;
		for (int count = items.Count; i < count; i++)
		{
			DataItem.ChangeValue(this, this[i], null);
		}
		items.Clear();
	}

	public bool Contains(DataItem item)
	{
		if (item != null)
		{
			return item.OwningCollection == this;
		}
		return false;
	}

	public int IndexOf(DataItem item)
	{
		if (item != null && item.OwningCollection == this)
		{
			return items.IndexOf(item);
		}
		return -1;
	}

	public void CopyTo(Array array, int index)
	{
		items.CopyTo(array, index);
	}

	internal void CopyTo(DataItemCollection dest)
	{
		if (dest == null)
		{
			throw new ArgumentNullException("dest");
		}
		if (dest != this)
		{
			dest.Clear();
			int i = 0;
			for (int count = Count; i < count; i++)
			{
				dest.Add(this[i].Clone());
			}
		}
	}
}
