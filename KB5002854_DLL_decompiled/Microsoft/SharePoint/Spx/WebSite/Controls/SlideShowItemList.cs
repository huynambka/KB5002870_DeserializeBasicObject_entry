using System;
using System.Collections;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

public sealed class SlideShowItemList : IList, ICollection, IEnumerable
{
	private ArrayList items;

	public bool IsReadOnly => items.IsReadOnly;

	public int Count => items.Count;

	public object SyncRoot => this;

	public bool IsSynchronized => items.IsSynchronized;

	bool IList.IsFixedSize => false;

	public SlideShowItem this[int index] => (SlideShowItem)items[index];

	object IList.this[int index]
	{
		get
		{
			return items[index];
		}
		set
		{
			items[index] = (SlideShowItem)value;
		}
	}

	public SlideShowItemList()
	{
		items = new ArrayList();
	}

	public void Add(SlideShowItem item)
	{
		items.Add(item);
	}

	int IList.Add(object item)
	{
		SlideShowItem value = (SlideShowItem)item;
		return items.Add(value);
	}

	public bool Contains(SlideShowItem item)
	{
		return items.Contains(item);
	}

	bool IList.Contains(object item)
	{
		return Contains((SlideShowItem)item);
	}

	public void Clear()
	{
		items.Clear();
	}

	public int IndexOf(SlideShowItem item)
	{
		return items.IndexOf(item);
	}

	int IList.IndexOf(object item)
	{
		return IndexOf((SlideShowItem)item);
	}

	public void Insert(int index, SlideShowItem item)
	{
		items.Insert(index, item);
	}

	void IList.Insert(int index, object item)
	{
		Insert(index, (SlideShowItem)item);
	}

	public void Remove(SlideShowItem item)
	{
		int num = IndexOf(item);
		if (num >= 0)
		{
			RemoveAt(num);
		}
	}

	void IList.Remove(object item)
	{
		Remove((SlideShowItem)item);
	}

	public void RemoveAt(int index)
	{
		items.RemoveAt(index);
	}

	public void CopyTo(Array array, int index)
	{
		items.CopyTo(array, index);
	}

	public IEnumerator GetEnumerator()
	{
		return items.GetEnumerator();
	}
}
