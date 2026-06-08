using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("287DFF2E-4C90-4907-B235-A7C2CBE0706B")]
public sealed class ValidationErrorCollection : IList, ICollection, IEnumerable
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
			if (!(value is ValidationError))
			{
				throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
			}
			items[index] = value;
		}
	}

	public int Count => items.Count;

	public ValidationError this[int index]
	{
		get
		{
			return (ValidationError)items[index];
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
		if (!(value is ValidationError))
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
		if (value != null && value is ValidationError)
		{
			return items.Contains(value);
		}
		return false;
	}

	int IList.IndexOf(object value)
	{
		if (value != null && value is ValidationError)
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
		if (!(value is ValidationError))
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
		if (value != null && value is ValidationError)
		{
			items.Remove(value);
		}
	}

	public int Add(ValidationError item)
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
		foreach (ValidationError item in items)
		{
			Add(item);
		}
	}

	public void Insert(int index, ValidationError item)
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

	public void Remove(ValidationError item)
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

	public bool Contains(ValidationError item)
	{
		if (item != null)
		{
			return items.Contains(item);
		}
		return false;
	}

	public int IndexOf(ValidationError item)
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

	public int Add(IModelComponent source, string error)
	{
		return items.Add(new ValidationError(source, error, ErrorPriority.High));
	}

	public int Add(IModelComponent source, string error, ErrorPriority priority)
	{
		return items.Add(new ValidationError(source, error, priority));
	}

	public int Add(IModelComponent source, string error, int errorCode)
	{
		return items.Add(new ValidationError(source, error, errorCode));
	}

	public int Add(IModelComponent source, string error, ErrorPriority priority, int errorCode)
	{
		return items.Add(new ValidationError(source, error, priority, errorCode));
	}
}
