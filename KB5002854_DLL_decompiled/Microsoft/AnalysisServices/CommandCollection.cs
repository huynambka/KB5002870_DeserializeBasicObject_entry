using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("96BAC2E7-D849-4146-8100-A7BF3C0A9617")]
public sealed class CommandCollection : IList, ICollection, IEnumerable
{
	private ArrayList items = new ArrayList();

	private MdxScript parent;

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
			if (!(value is Command))
			{
				throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
			}
			if (!IsCommandCompatible(value as Command, out var error))
			{
				throw new ArgumentException(error);
			}
			items[index] = value;
		}
	}

	public int Count => items.Count;

	public Command this[int index]
	{
		get
		{
			return (Command)items[index];
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value", SR.Collections_CannotAddANullItem);
			}
			if (!IsCommandCompatible(value, out var error))
			{
				throw new ArgumentException(error);
			}
			items[index] = value;
		}
	}

	public CommandCollection()
	{
	}

	public CommandCollection(MdxScript parent)
	{
		this.parent = parent;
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
		if (!(value is Command))
		{
			throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
		}
		if (items.Contains(value))
		{
			throw new ArgumentException(SR.Collections_ItemAlreadyExists, "value");
		}
		if (!IsCommandCompatible(value as Command, out var error))
		{
			throw new ArgumentException(error);
		}
		return items.Add(value);
	}

	bool IList.Contains(object value)
	{
		if (value != null && value is Command)
		{
			return items.Contains(value);
		}
		return false;
	}

	int IList.IndexOf(object value)
	{
		if (value != null && value is Command)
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
		if (!(value is Command))
		{
			throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
		}
		if (items.Contains(value))
		{
			throw new ArgumentException(SR.Collections_ItemAlreadyExists, "value");
		}
		if (!IsCommandCompatible(value as Command, out var error))
		{
			throw new ArgumentException(error);
		}
		items.Insert(index, value);
	}

	void IList.Remove(object value)
	{
		if (value != null && value is Command)
		{
			items.Remove(value);
		}
	}

	public int Add(Command item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item", SR.Collections_CannotAddANullItem);
		}
		if (items.Contains(item))
		{
			throw new ArgumentException(SR.Collections_ItemAlreadyExists, "item");
		}
		if (!IsCommandCompatible(item, out var error))
		{
			throw new ArgumentException(error);
		}
		return items.Add(item);
	}

	public void AddRange(ICollection items)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		foreach (Command item in items)
		{
			Add(item);
		}
	}

	public void Insert(int index, Command item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item", SR.Collections_CannotAddANullItem);
		}
		if (items.Contains(item))
		{
			throw new ArgumentException(SR.Collections_ItemAlreadyExists, "item");
		}
		if (!IsCommandCompatible(item, out var error))
		{
			throw new ArgumentException(error);
		}
		items.Insert(index, item);
	}

	public void Remove(Command item)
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

	public bool Contains(Command item)
	{
		if (item != null)
		{
			return items.Contains(item);
		}
		return false;
	}

	public int IndexOf(Command item)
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

	internal void CopyTo(CommandCollection col)
	{
		if (col == null)
		{
			throw new ArgumentNullException("col");
		}
		col.Clear();
		foreach (Command item in (IEnumerable)this)
		{
			col.Add(item.Clone());
		}
	}

	private bool IsCommandCompatible(Command cmd, out string error)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		error = null;
		if (parent != null)
		{
			return cmd.IsCompatible(((ModelComponent)parent).GetModelType(), ((ModelComponent)parent).GetCompatibilityLevel(), out error);
		}
		return true;
	}
}
