using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("60e824e7-9b4f-425c-9078-293280a5a8c1")]
public sealed class ExternalRoleMemberCollection : IList, ICollection, IEnumerable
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
			if (!(value is ExternalRoleMember))
			{
				throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
			}
			items[index] = value;
		}
	}

	public int Count => items.Count;

	public ExternalRoleMember this[int index]
	{
		get
		{
			return (ExternalRoleMember)items[index];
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
		if (!(value is ExternalRoleMember))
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
		return items.Contains(value);
	}

	int IList.IndexOf(object value)
	{
		return items.IndexOf(value);
	}

	void IList.Insert(int index, object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value", SR.Collections_CannotAddANullItem);
		}
		if (!(value is ExternalRoleMember))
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
		items.Remove(value);
	}

	public int Add(ExternalRoleMember item)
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
		foreach (ExternalRoleMember item in items)
		{
			Add(item);
		}
	}

	public void Insert(int index, ExternalRoleMember item)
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

	public void Remove(ExternalRoleMember item)
	{
		items.Remove(item);
	}

	public void RemoveAt(int index)
	{
		items.RemoveAt(index);
	}

	public void Clear()
	{
		items.Clear();
	}

	public bool Contains(ExternalRoleMember item)
	{
		return items.Contains(item);
	}

	public int IndexOf(ExternalRoleMember item)
	{
		return items.IndexOf(item);
	}

	public void CopyTo(Array array, int index)
	{
		items.CopyTo(array, index);
	}

	internal void CopyTo(ExternalRoleMemberCollection col)
	{
		if (col == null)
		{
			throw new ArgumentNullException("col");
		}
		col.items.Clear();
		foreach (ExternalRoleMember item in items)
		{
			col.items.Add(item.Clone());
		}
	}
}
