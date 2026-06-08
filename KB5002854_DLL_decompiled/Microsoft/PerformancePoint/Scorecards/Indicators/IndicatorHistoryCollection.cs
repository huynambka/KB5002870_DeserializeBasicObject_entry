using System;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.Indicators;

[KnownType(typeof(Indicator))]
[Serializable]
public class IndicatorHistoryCollection : FirstClassElementHistoryCollection, ICloneable
{
	public new virtual Indicator this[int index]
	{
		get
		{
			return base.InnerList[index] as Indicator;
		}
		set
		{
			base.InnerList[index] = value;
		}
	}

	public virtual void Add(Indicator value)
	{
		base.InnerList.Add(value);
	}

	public new virtual Indicator ItemAt(int index)
	{
		return base.InnerList[index] as Indicator;
	}

	public virtual int IndexOf(Indicator value)
	{
		return base.InnerList.IndexOf(value);
	}

	public virtual void Insert(int index, Indicator value)
	{
		base.InnerList.Insert(index, value);
	}

	public virtual bool Contains(Indicator value)
	{
		return base.InnerList.Contains(value);
	}

	public virtual void Remove(Indicator value)
	{
		base.InnerList.Remove(value);
	}

	public virtual void CopyTo(IndicatorHistoryCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((Indicator)base.InnerList[i]);
		}
	}
}
