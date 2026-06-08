using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("70FE779E-D08F-49ee-A662-E8496701058C")]
public sealed class ImpactDetailCollection : IList, ICollection, IEnumerable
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
			if (!(value is ImpactDetail))
			{
				throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
			}
			items[index] = value;
		}
	}

	public int Count => items.Count;

	public ImpactDetail this[int index]
	{
		get
		{
			return (ImpactDetail)items[index];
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
		if (!(value is ImpactDetail))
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
		if (value != null && value is ImpactDetail)
		{
			return items.Contains(value);
		}
		return false;
	}

	int IList.IndexOf(object value)
	{
		if (value != null && value is ImpactDetail)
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
		if (!(value is ImpactDetail))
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
		if (value != null && value is ImpactDetail)
		{
			items.Remove(value);
		}
	}

	public int Add(ImpactDetail item)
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
		foreach (ImpactDetail item in items)
		{
			Add(item);
		}
	}

	public void Insert(int index, ImpactDetail item)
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

	public void Remove(ImpactDetail item)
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

	public bool Contains(ImpactDetail item)
	{
		if (item != null)
		{
			return items.Contains(item);
		}
		return false;
	}

	public int IndexOf(ImpactDetail item)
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

	public ArrayList GetInvalidObjects()
	{
		ArrayList arrayList = new ArrayList();
		foreach (ImpactDetail item in (IEnumerable)this)
		{
			if (item.Impact == ImpactAnalysisType.Invalid)
			{
				object obj = item.Object;
				if (obj == null)
				{
					obj = item.ObjectReference;
				}
				if (obj != null)
				{
					arrayList.Add(obj);
				}
			}
		}
		return arrayList;
	}

	public ArrayList GetUnprocessedObjects()
	{
		ArrayList arrayList = new ArrayList();
		foreach (ImpactDetail item in (IEnumerable)this)
		{
			if (item.Impact == ImpactAnalysisType.Unprocessed)
			{
				object obj = item.Object;
				if (obj == null)
				{
					obj = item.ObjectReference;
				}
				if (obj != null)
				{
					arrayList.Add(obj);
				}
			}
		}
		return arrayList;
	}
}
