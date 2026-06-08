using System;
using System.Collections;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class FirstClassElementHistoryCollection : CollectionBase, ICloneable
{
	public virtual FirstClassElement this[int index]
	{
		get
		{
			return base.InnerList[index] as FirstClassElement;
		}
		set
		{
			base.InnerList[index] = value;
		}
	}

	public virtual object Clone()
	{
		FirstClassElementHistoryCollection firstClassElementHistoryCollection = new FirstClassElementHistoryCollection();
		foreach (FirstClassElement inner in base.InnerList)
		{
			firstClassElementHistoryCollection.Add((FirstClassElement)inner.Clone());
		}
		return firstClassElementHistoryCollection;
	}

	public virtual void Add(FirstClassElement value)
	{
		base.InnerList.Add(value);
	}

	public virtual FirstClassElement ItemAt(int index)
	{
		return base.InnerList[index] as FirstClassElement;
	}

	public virtual int IndexOf(FirstClassElement value)
	{
		return base.InnerList.IndexOf(value);
	}

	public virtual void AddRange(ICollection collection)
	{
		base.InnerList.AddRange(collection);
	}

	public virtual void Insert(int index, FirstClassElement value)
	{
		base.InnerList.Insert(index, value);
	}

	public virtual bool Contains(FirstClassElement value)
	{
		return base.InnerList.Contains(value);
	}

	public virtual void Remove(FirstClassElement value)
	{
		base.InnerList.Remove(value);
	}

	public virtual void CopyTo(FirstClassElementHistoryCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((FirstClassElement)base.InnerList[i]);
		}
	}

	public virtual void Sort(IComparer comparer)
	{
		base.InnerList.Sort(comparer);
	}
}
