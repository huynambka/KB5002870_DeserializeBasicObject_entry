using System;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(Dashboard))]
[Serializable]
public class DashboardHistoryCollection : FirstClassElementHistoryCollection, ICloneable
{
	public new virtual Dashboard this[int index]
	{
		get
		{
			return base.InnerList[index] as Dashboard;
		}
		set
		{
			base.InnerList[index] = value;
		}
	}

	public virtual void Add(Dashboard value)
	{
		base.InnerList.Add(value);
	}

	public new virtual Dashboard ItemAt(int index)
	{
		return base.InnerList[index] as Dashboard;
	}

	public virtual int IndexOf(Dashboard value)
	{
		return base.InnerList.IndexOf(value);
	}

	public virtual void Insert(int index, Dashboard value)
	{
		base.InnerList.Insert(index, value);
	}

	public virtual bool Contains(Dashboard value)
	{
		return base.InnerList.Contains(value);
	}

	public virtual void Remove(Dashboard value)
	{
		base.InnerList.Remove(value);
	}

	public virtual void CopyTo(DashboardHistoryCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((Dashboard)base.InnerList[i]);
		}
	}
}
