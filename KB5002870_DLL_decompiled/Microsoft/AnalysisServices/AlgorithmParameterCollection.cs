using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("8FDB2E6F-E045-45a8-8587-D3D491FF2E22")]
public sealed class AlgorithmParameterCollection : IList, ICollection, IEnumerable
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
			throw new InvalidOperationException(SR.Collections_CannotSetItems(typeof(AlgorithmParameterCollection).Name));
		}
	}

	public int Count => items.Count;

	public AlgorithmParameter this[int index] => (AlgorithmParameter)items[index];

	public AlgorithmParameter this[string name]
	{
		get
		{
			int num = IndexOf(name);
			if (num == -1)
			{
				throw Utils.CreateItemNotFoundException(name, "Name", typeof(AlgorithmParameter).Name);
			}
			return (AlgorithmParameter)items[num];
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
		if (!(value is AlgorithmParameter item))
		{
			throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
		}
		return Add(item);
	}

	bool IList.Contains(object value)
	{
		if (value is AlgorithmParameter item)
		{
			return Contains(item);
		}
		return false;
	}

	int IList.IndexOf(object value)
	{
		if (value is AlgorithmParameter item)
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
		if (!(value is AlgorithmParameter item))
		{
			throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
		}
		Insert(index, item);
	}

	void IList.Remove(object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value", SR.Collections_RemoveNullObject(typeof(AlgorithmParameterCollection).Name));
		}
		if (!(value is AlgorithmParameter item))
		{
			throw new ArgumentException(SR.Collections_RemoveObjectOfInvalidType(typeof(AlgorithmParameterCollection).Name, value.GetType().Name));
		}
		Remove(item);
	}

	public AlgorithmParameter Find(string name)
	{
		int num = IndexOf(name);
		if (num != -1)
		{
			return (AlgorithmParameter)items[num];
		}
		return null;
	}

	public int Add(AlgorithmParameter item)
	{
		int count = Count;
		Insert(count, item);
		return count;
	}

	public AlgorithmParameter Add(string name, object value)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		AlgorithmParameter algorithmParameter = new AlgorithmParameter(name, value);
		Add(algorithmParameter);
		return algorithmParameter;
	}

	public void Insert(int index, AlgorithmParameter item)
	{
		if (index < 0 || index > items.Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		if (item == null)
		{
			throw new ArgumentNullException("item", SR.Collections_CannotAddANullItem);
		}
		if (item.owningCollection == this)
		{
			throw new InvalidOperationException(SR.Collections_ItemIsAlreadyInCollectionException(item.Name, typeof(AlgorithmParameter).Name, typeof(AlgorithmParameterCollection).Name));
		}
		if (item.owningCollection != null)
		{
			throw new InvalidOperationException(SR.Collections_ItemIsAlreadyInAnotherCollection(typeof(AlgorithmParameter).Name, typeof(AlgorithmParameterCollection).Name));
		}
		if (item.Name == null)
		{
			throw new ArgumentException(SR.ValueIsRequired("Name"), "item");
		}
		if (Contains(item.Name))
		{
			throw new InvalidOperationException(SR.Collections_NameIsNotUnique(item.Name, typeof(AlgorithmParameter).Name));
		}
		items.Insert(index, item);
		item.owningCollection = this;
	}

	public AlgorithmParameter Insert(int index, string name, object value)
	{
		if (index < 0 || index > items.Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		AlgorithmParameter algorithmParameter = new AlgorithmParameter(name, value);
		Insert(index, algorithmParameter);
		return algorithmParameter;
	}

	public void Remove(AlgorithmParameter item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item", SR.Collections_RemoveNullObject(typeof(AlgorithmParameterCollection).Name));
		}
		int num = items.IndexOf(item);
		if (num == -1)
		{
			throw new ArgumentException(SR.Collections_RemoveInexistentObject(typeof(AlgorithmParameterCollection).Name), "item");
		}
		items.RemoveAt(num);
		item.owningCollection = null;
	}

	public void Remove(string name)
	{
		int num = IndexOf(name);
		if (num != -1)
		{
			RemoveAt(num);
		}
	}

	public void RemoveAt(int index)
	{
		((AlgorithmParameter)items[index]).owningCollection = null;
		items.RemoveAt(index);
	}

	public void Clear()
	{
		int i = 0;
		for (int count = items.Count; i < count; i++)
		{
			this[i].owningCollection = null;
		}
		items.Clear();
	}

	public bool Contains(AlgorithmParameter item)
	{
		if (item != null)
		{
			return item.owningCollection == this;
		}
		return false;
	}

	public bool Contains(string name)
	{
		return IndexOf(name) != -1;
	}

	public int IndexOf(AlgorithmParameter item)
	{
		if (item != null && item.owningCollection == this)
		{
			return items.IndexOf(item);
		}
		return -1;
	}

	public int IndexOf(string name)
	{
		name = Utils.Trim(name);
		if (name == null)
		{
			return -1;
		}
		int i = 0;
		for (int count = items.Count; i < count; i++)
		{
			if (string.Compare(Utils.Trim(((AlgorithmParameter)items[i]).Name), name, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	public void CopyTo(Array array, int index)
	{
		items.CopyTo(array, index);
	}

	public void CopyTo(AlgorithmParameterCollection col)
	{
		if (col == null)
		{
			throw new ArgumentNullException("col");
		}
		if (col != this)
		{
			col.Clear();
			int i = 0;
			for (int count = items.Count; i < count; i++)
			{
				col.Insert(i, this[i].Clone());
			}
		}
	}
}
