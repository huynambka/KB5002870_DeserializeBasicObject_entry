using System;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(DataSource))]
[Serializable]
public class DataSourceHistoryCollection : FirstClassElementHistoryCollection, ICloneable
{
	public new virtual DataSource this[int index]
	{
		get
		{
			return base.InnerList[index] as DataSource;
		}
		set
		{
			base.InnerList[index] = value;
		}
	}

	public virtual void Add(DataSource value)
	{
		base.InnerList.Add(value);
	}

	public new virtual DataSource ItemAt(int index)
	{
		return base.InnerList[index] as DataSource;
	}

	public virtual int IndexOf(DataSource value)
	{
		return base.InnerList.IndexOf(value);
	}

	public virtual void Insert(int index, DataSource value)
	{
		base.InnerList.Insert(index, value);
	}

	public virtual bool Contains(DataSource value)
	{
		return base.InnerList.Contains(value);
	}

	public virtual void Remove(DataSource value)
	{
		base.InnerList.Remove(value);
	}

	public virtual void CopyTo(DataSourceHistoryCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((DataSource)base.InnerList[i]);
		}
	}
}
