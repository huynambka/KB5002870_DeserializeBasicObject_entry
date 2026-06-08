using System;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(Filter))]
[Serializable]
public class FilterHistoryCollection : FirstClassElementHistoryCollection, ICloneable
{
	public new virtual Filter this[int index]
	{
		get
		{
			return base.InnerList[index] as Filter;
		}
		set
		{
			base.InnerList[index] = value;
		}
	}

	public virtual void Add(Filter value)
	{
		base.InnerList.Add(value);
	}

	public new virtual Filter ItemAt(int index)
	{
		return base.InnerList[index] as Filter;
	}

	public virtual int IndexOf(Filter value)
	{
		return base.InnerList.IndexOf(value);
	}

	public virtual void Insert(int index, Filter value)
	{
		base.InnerList.Insert(index, value);
	}

	public virtual bool Contains(Filter value)
	{
		return base.InnerList.Contains(value);
	}

	public virtual void Remove(Filter value)
	{
		base.InnerList.Remove(value);
	}

	public virtual void CopyTo(FilterCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((Filter)base.InnerList[i]);
		}
	}
}
