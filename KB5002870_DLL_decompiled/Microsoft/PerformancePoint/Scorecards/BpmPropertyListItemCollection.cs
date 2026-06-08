using System;
using System.Collections;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class BpmPropertyListItemCollection : CollectionBase
{
	public virtual BpmPropertyListItem this[int index]
	{
		get
		{
			return base.InnerList[index] as BpmPropertyListItem;
		}
		set
		{
			base.InnerList[index] = value;
		}
	}

	public virtual object Clone()
	{
		BpmPropertyListItemCollection bpmPropertyListItemCollection = new BpmPropertyListItemCollection();
		foreach (BpmPropertyListItem inner in base.InnerList)
		{
			bpmPropertyListItemCollection.Add((BpmPropertyListItem)inner.Clone());
		}
		return bpmPropertyListItemCollection;
	}

	public virtual void Add(BpmPropertyListItem value)
	{
		if (value != null)
		{
			base.InnerList.Add(value);
		}
	}

	public virtual BpmPropertyListItem ItemAt(int index)
	{
		return base.InnerList[index] as BpmPropertyListItem;
	}

	public virtual int IndexOf(BpmPropertyListItem value)
	{
		return base.InnerList.IndexOf(value);
	}

	public virtual void AddRange(ICollection collection)
	{
		if (collection != null)
		{
			base.InnerList.AddRange(collection);
		}
	}

	public virtual void Insert(int index, BpmPropertyListItem value)
	{
		base.InnerList.Insert(index, value);
	}

	public virtual bool Contains(BpmPropertyListItem value)
	{
		return base.InnerList.Contains(value);
	}

	public virtual void Remove(BpmPropertyListItem value)
	{
		base.InnerList.Remove(value);
	}

	public virtual void CopyTo(BpmPropertyListItemCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((BpmPropertyListItem)base.InnerList[i]);
		}
	}

	public virtual void Validate()
	{
		foreach (BpmPropertyListItem item in base.List)
		{
			item.Validate();
		}
	}
}
