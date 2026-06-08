using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("52478F9D-620A-4fc4-98F4-E594BEA9E676")]
public sealed class ServerPropertyCollection : IList, ICollection, IEnumerable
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
			throw new InvalidOperationException(SR.Collections_CannotSetItems(typeof(ServerPropertyCollection).Name));
		}
	}

	public int Count => items.Count;

	public ServerProperty this[int index] => (ServerProperty)items[index];

	public ServerProperty this[string name]
	{
		get
		{
			int num = IndexOf(name);
			if (num == -1)
			{
				throw Utils.CreateItemNotFoundException(name, "Name", typeof(ServerProperty).Name);
			}
			return (ServerProperty)items[num];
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
		if (!(value is ServerProperty item))
		{
			throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
		}
		return Add(item);
	}

	bool IList.Contains(object value)
	{
		if (value is ServerProperty item)
		{
			return Contains(item);
		}
		return false;
	}

	int IList.IndexOf(object value)
	{
		if (value is ServerProperty item)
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
		if (!(value is ServerProperty item))
		{
			throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
		}
		Insert(index, item);
	}

	void IList.Remove(object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value", SR.Collections_RemoveNullObject(typeof(ServerPropertyCollection).Name));
		}
		if (!(value is ServerProperty item))
		{
			throw new ArgumentException(SR.Collections_RemoveObjectOfInvalidType(typeof(ServerPropertyCollection).Name, value.GetType().Name));
		}
		Remove(item);
	}

	public ServerProperty Find(string name)
	{
		int num = IndexOf(name);
		if (num != -1)
		{
			return (ServerProperty)items[num];
		}
		return null;
	}

	public int Add(ServerProperty item)
	{
		int count = Count;
		Insert(count, item);
		return count;
	}

	public ServerProperty Add(string name, string value)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		ServerProperty serverProperty = new ServerProperty(name, value);
		Add(serverProperty);
		return serverProperty;
	}

	public void Insert(int index, ServerProperty item)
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
			throw new InvalidOperationException(SR.Collections_ItemIsAlreadyInCollectionException(item.Name, typeof(ServerProperty).Name, typeof(ServerPropertyCollection).Name));
		}
		if (item.owningCollection != null)
		{
			throw new InvalidOperationException(SR.Collections_ItemIsAlreadyInAnotherCollection(typeof(ServerProperty).Name, typeof(ServerPropertyCollection).Name));
		}
		if (item.Name == null)
		{
			throw new ArgumentException(SR.ValueIsRequired("Name"), "item");
		}
		if (Contains(item.Name))
		{
			throw new InvalidOperationException(SR.Collections_NameIsNotUnique(item.Name, typeof(ServerProperty).Name));
		}
		items.Insert(index, item);
		item.owningCollection = this;
	}

	public ServerProperty Insert(int index, string name, string value)
	{
		if (index < 0 || index > items.Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		ServerProperty serverProperty = new ServerProperty(name, value);
		Insert(index, serverProperty);
		return serverProperty;
	}

	public void Remove(ServerProperty item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item", SR.Collections_RemoveNullObject(typeof(ServerPropertyCollection).Name));
		}
		int num = items.IndexOf(item);
		if (num == -1)
		{
			throw new ArgumentException(SR.Collections_RemoveInexistentObject(typeof(ServerPropertyCollection).Name), "item");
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
		((ServerProperty)items[index]).owningCollection = null;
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

	public bool Contains(ServerProperty item)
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

	public int IndexOf(ServerProperty item)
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
			if (string.Compare(Utils.Trim(((ServerProperty)items[i]).Name), name, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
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

	public void CopyTo(ServerPropertyCollection col)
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
