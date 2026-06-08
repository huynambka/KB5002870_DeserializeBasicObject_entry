using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(KpiMeasureValue))]
[Serializable]
public class KpiMeasureValueCollection : CollectionBase, ICloneable
{
	public KpiMeasureValue this[int index]
	{
		get
		{
			return (KpiMeasureValue)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public int Add(KpiMeasureValue value)
	{
		return base.List.Add(value);
	}

	public int IndexOf(KpiMeasureValue value)
	{
		return base.List.IndexOf(value);
	}

	public void Insert(int index, KpiMeasureValue value)
	{
		base.List.Insert(index, value);
	}

	public void Remove(KpiMeasureValue value)
	{
		base.List.Remove(value);
	}

	public bool Contains(KpiMeasureValue value)
	{
		return base.List.Contains(value);
	}

	public void AddRange(ICollection c)
	{
		base.InnerList.AddRange(c);
	}

	public virtual object Clone()
	{
		KpiMeasureValueCollection kpiMeasureValueCollection = new KpiMeasureValueCollection();
		foreach (KpiMeasureValue inner in base.InnerList)
		{
			kpiMeasureValueCollection.Add((KpiMeasureValue)inner.Clone());
		}
		return kpiMeasureValueCollection;
	}

	public virtual void CopyTo(KpiMeasureValueCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((KpiMeasureValue)base.InnerList[i]);
		}
	}
}
