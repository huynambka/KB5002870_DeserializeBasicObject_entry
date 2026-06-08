using System;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(ReportView))]
[Serializable]
public class ReportViewHistoryCollection : FirstClassElementHistoryCollection, ICloneable
{
	public new virtual ReportView this[int index]
	{
		get
		{
			return base.InnerList[index] as ReportView;
		}
		set
		{
			base.InnerList[index] = value;
		}
	}

	public virtual void Add(ReportView value)
	{
		base.InnerList.Add(value);
	}

	public new virtual ReportView ItemAt(int index)
	{
		return base.InnerList[index] as ReportView;
	}

	public virtual int IndexOf(ReportView value)
	{
		return base.InnerList.IndexOf(value);
	}

	public virtual void Insert(int index, ReportView value)
	{
		base.InnerList.Insert(index, value);
	}

	public virtual bool Contains(ReportView value)
	{
		return base.InnerList.Contains(value);
	}

	public virtual void Remove(ReportView value)
	{
		base.InnerList.Remove(value);
	}

	public virtual void CopyTo(ReportViewHistoryCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((ReportView)base.InnerList[i]);
		}
	}
}
