using System;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(Kpi))]
[Serializable]
public class KpiHistoryCollection : FirstClassElementHistoryCollection, ICloneable
{
	public new virtual Kpi this[int index]
	{
		get
		{
			return base.InnerList[index] as Kpi;
		}
		set
		{
			base.InnerList[index] = value;
		}
	}

	public virtual void Add(Kpi value)
	{
		base.InnerList.Add(value);
	}

	public new virtual Kpi ItemAt(int index)
	{
		return base.InnerList[index] as Kpi;
	}

	public virtual int IndexOf(Kpi value)
	{
		return base.InnerList.IndexOf(value);
	}

	public virtual void Insert(int index, Kpi value)
	{
		base.InnerList.Insert(index, value);
	}

	public virtual bool Contains(Kpi value)
	{
		return base.InnerList.Contains(value);
	}

	public virtual void Remove(Kpi value)
	{
		base.InnerList.Remove(value);
	}

	public virtual void CopyTo(KpiHistoryCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((Kpi)base.InnerList[i]);
		}
	}
}
