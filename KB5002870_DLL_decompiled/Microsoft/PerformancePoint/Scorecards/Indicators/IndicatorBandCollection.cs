using System;
using System.Collections;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.Indicators;

[KnownType(typeof(IndicatorBand))]
[Serializable]
public class IndicatorBandCollection : CollectionBase
{
	public virtual IndicatorBand this[int index]
	{
		get
		{
			return base.InnerList[index] as IndicatorBand;
		}
		set
		{
			base.InnerList[index] = value;
		}
	}

	public virtual object Clone()
	{
		IndicatorBandCollection indicatorBandCollection = new IndicatorBandCollection();
		foreach (IndicatorBand inner in base.InnerList)
		{
			indicatorBandCollection.Add((IndicatorBand)inner.Clone());
		}
		return indicatorBandCollection;
	}

	public virtual void Add(IndicatorBand value)
	{
		base.InnerList.Add(value);
	}

	public virtual IndicatorBand ItemAt(int index)
	{
		return base.InnerList[index] as IndicatorBand;
	}

	public virtual int IndexOf(IndicatorBand value)
	{
		return base.InnerList.IndexOf(value);
	}

	public virtual void AddRange(ICollection collection)
	{
		base.InnerList.AddRange(collection);
	}

	public virtual void Insert(int index, IndicatorBand value)
	{
		base.InnerList.Insert(index, value);
	}

	public virtual bool Contains(IndicatorBand value)
	{
		return base.InnerList.Contains(value);
	}

	public virtual void Remove(IndicatorBand value)
	{
		base.InnerList.Remove(value);
	}

	public virtual void CopyTo(IndicatorBandCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((IndicatorBand)base.InnerList[i]);
		}
	}

	public virtual void Validate()
	{
		foreach (IndicatorBand inner in base.InnerList)
		{
			if (inner != null)
			{
				inner.Validate();
				continue;
			}
			string msg = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidObject"), new object[1] { typeof(IndicatorBand).ToString() });
			throw new BpmException(msg, ErrorCode.InvalidObject);
		}
	}
}
