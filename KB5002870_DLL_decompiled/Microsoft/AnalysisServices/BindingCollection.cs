using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("5585CD17-B90F-4ebd-ADB5-2FCBAD33B4B8")]
public sealed class BindingCollection : IList, ICollection, IEnumerable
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
			if (!(value is Binding value2))
			{
				throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
			}
			this[index] = value2;
		}
	}

	public int Count => items.Count;

	public Binding this[int index]
	{
		get
		{
			return (Binding)items[index];
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			Binding.ChangeValue(this, (Binding)items[index], value);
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
		if (!(value is Binding item))
		{
			throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
		}
		return Add(item);
	}

	bool IList.Contains(object value)
	{
		if (value is Binding item)
		{
			return Contains(item);
		}
		return false;
	}

	int IList.IndexOf(object value)
	{
		Binding item = value as Binding;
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
		if (!(value is Binding item))
		{
			throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
		}
		Insert(index, item);
	}

	void IList.Remove(object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value", SR.Collections_RemoveNullObject(typeof(BindingCollection).Name));
		}
		if (!(value is Binding item))
		{
			throw new ArgumentException(SR.Collections_RemoveObjectOfInvalidType(typeof(BindingCollection).Name, value.GetType().Name));
		}
		Remove(item);
	}

	public BindingCollection()
	{
	}

	internal BindingCollection(DrillThroughAction parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		this.parent = (ModelComponent)(object)parent;
	}

	public int Add(Binding item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item", SR.Collections_CannotAddANullItem);
		}
		Binding.ChangeValue(this, null, item);
		return items.Add(item);
	}

	public void Insert(int index, Binding item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item", SR.Collections_CannotAddANullItem);
		}
		if (index < 0 || index > items.Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		Binding.ChangeValue(this, null, item);
		items.Insert(index, item);
	}

	public void Remove(Binding item)
	{
		if (!Contains(item))
		{
			throw new InvalidOperationException(SR.Collections_RemoveInexistentObject(typeof(BindingCollection).Name));
		}
		Binding.ChangeValue(this, item, null);
		items.Remove(item);
	}

	public void RemoveAt(int index)
	{
		Binding.ChangeValue(this, this[index], null);
		items.RemoveAt(index);
	}

	public void Clear()
	{
		int i = 0;
		for (int count = items.Count; i < count; i++)
		{
			Binding.ChangeValue(this, this[i], null);
		}
		items.Clear();
	}

	public bool Contains(Binding item)
	{
		if (item != null)
		{
			return item.OwningCollection == this;
		}
		return false;
	}

	public int IndexOf(Binding item)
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

	internal void CopyTo(BindingCollection dest)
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
