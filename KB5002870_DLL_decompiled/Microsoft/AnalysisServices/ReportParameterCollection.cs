using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("EE87FC61-B507-4499-8DAF-F21EDA680E6C")]
public sealed class ReportParameterCollection : IList, ICollection, IEnumerable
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
			throw new InvalidOperationException(SR.Collections_CannotSetItems(typeof(ReportParameterCollection).Name));
		}
	}

	public int Count => items.Count;

	public ReportParameter this[int index] => (ReportParameter)items[index];

	public ReportParameter this[string name]
	{
		get
		{
			int num = IndexOf(name);
			if (num == -1)
			{
				throw Utils.CreateItemNotFoundException(name, "Name", typeof(ReportParameter).Name);
			}
			return (ReportParameter)items[num];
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
		if (!(value is ReportParameter item))
		{
			throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
		}
		return Add(item);
	}

	bool IList.Contains(object value)
	{
		if (value is ReportParameter item)
		{
			return Contains(item);
		}
		return false;
	}

	int IList.IndexOf(object value)
	{
		if (value is ReportParameter item)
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
		if (!(value is ReportParameter item))
		{
			throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
		}
		Insert(index, item);
	}

	void IList.Remove(object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value", SR.Collections_RemoveNullObject(typeof(ReportParameterCollection).Name));
		}
		if (!(value is ReportParameter item))
		{
			throw new ArgumentException(SR.Collections_RemoveObjectOfInvalidType(typeof(ReportParameterCollection).Name, value.GetType().Name));
		}
		Remove(item);
	}

	public ReportParameter Find(string name)
	{
		int num = IndexOf(name);
		if (num != -1)
		{
			return (ReportParameter)items[num];
		}
		return null;
	}

	public int Add(ReportParameter item)
	{
		int count = Count;
		Insert(count, item);
		return count;
	}

	public ReportParameter Add(string name, string value)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		ReportParameter reportParameter = new ReportParameter(name, value);
		Add(reportParameter);
		return reportParameter;
	}

	public void Insert(int index, ReportParameter item)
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
			throw new InvalidOperationException(SR.Collections_ItemIsAlreadyInCollectionException(item.Name, typeof(ReportParameter).Name, typeof(ReportParameterCollection).Name));
		}
		if (item.owningCollection != null)
		{
			throw new InvalidOperationException(SR.Collections_ItemIsAlreadyInAnotherCollection(typeof(ReportParameter).Name, typeof(ReportParameterCollection).Name));
		}
		if (item.Name == null)
		{
			throw new ArgumentException(SR.ValueIsRequired("Name"), "item");
		}
		if (Contains(item.Name))
		{
			throw new InvalidOperationException(SR.Collections_NameIsNotUnique(item.Name, typeof(ReportParameter).Name));
		}
		items.Insert(index, item);
		item.owningCollection = this;
	}

	public ReportParameter Insert(int index, string name, string value)
	{
		if (index < 0 || index > items.Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		ReportParameter reportParameter = new ReportParameter(name, value);
		Insert(index, reportParameter);
		return reportParameter;
	}

	public void Remove(ReportParameter item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item", SR.Collections_RemoveNullObject(typeof(ReportParameterCollection).Name));
		}
		int num = items.IndexOf(item);
		if (num == -1)
		{
			throw new ArgumentException(SR.Collections_RemoveInexistentObject(typeof(ReportParameterCollection).Name), "item");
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
		((ReportParameter)items[index]).owningCollection = null;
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

	public bool Contains(ReportParameter item)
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

	public int IndexOf(ReportParameter item)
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
			if (string.Compare(Utils.Trim(((ReportParameter)items[i]).Name), name, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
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

	public void CopyTo(ReportParameterCollection col)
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
