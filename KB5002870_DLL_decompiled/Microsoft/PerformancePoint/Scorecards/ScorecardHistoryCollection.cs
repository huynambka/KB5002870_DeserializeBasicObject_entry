using System;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(Scorecard))]
[Serializable]
public class ScorecardHistoryCollection : FirstClassElementHistoryCollection, ICloneable
{
	public new virtual Scorecard this[int index]
	{
		get
		{
			return base.InnerList[index] as Scorecard;
		}
		set
		{
			base.InnerList[index] = value;
		}
	}

	public virtual void Add(Scorecard value)
	{
		base.InnerList.Add(value);
	}

	public new virtual Scorecard ItemAt(int index)
	{
		return base.InnerList[index] as Scorecard;
	}

	public virtual int IndexOf(Scorecard value)
	{
		return base.InnerList.IndexOf(value);
	}

	public virtual void Insert(int index, Scorecard value)
	{
		base.InnerList.Insert(index, value);
	}

	public virtual bool Contains(Scorecard value)
	{
		return base.InnerList.Contains(value);
	}

	public virtual void Remove(Scorecard value)
	{
		base.InnerList.Remove(value);
	}

	public virtual void CopyTo(ScorecardHistoryCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((Scorecard)base.InnerList[i]);
		}
	}
}
