using System;
using System.Collections;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

public sealed class StockListItemList : IList, ICollection, IEnumerable
{
	private ArrayList items;

	public bool IsReadOnly => items.IsReadOnly;

	public int Count => items.Count;

	public object SyncRoot => this;

	public bool IsSynchronized => items.IsSynchronized;

	bool IList.IsFixedSize => false;

	public StockListItem this[int index] => (StockListItem)items[index];

	object IList.this[int index]
	{
		get
		{
			return items[index];
		}
		set
		{
			items[index] = (StockListItem)value;
		}
	}

	public StockListItemList()
	{
		items = new ArrayList();
	}

	public void Add(StockListItem item)
	{
		items.Add(item);
	}

	int IList.Add(object item)
	{
		StockListItem value = (StockListItem)item;
		return items.Add(value);
	}

	public bool Contains(StockListItem item)
	{
		return items.Contains(item);
	}

	bool IList.Contains(object item)
	{
		return Contains((StockListItem)item);
	}

	public void Clear()
	{
		items.Clear();
	}

	public int IndexOf(StockListItem item)
	{
		return items.IndexOf(item);
	}

	int IList.IndexOf(object item)
	{
		return IndexOf((StockListItem)item);
	}

	public void Insert(int index, StockListItem item)
	{
		items.Insert(index, item);
	}

	void IList.Insert(int index, object item)
	{
		Insert(index, (StockListItem)item);
	}

	public void Remove(StockListItem item)
	{
		int num = IndexOf(item);
		if (num >= 0)
		{
			RemoveAt(num);
		}
	}

	void IList.Remove(object item)
	{
		Remove((StockListItem)item);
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
