using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(KpiValue))]
[Serializable]
public class KpiValueCollection : CollectionBase, ICloneable
{
	public KpiValue this[int index]
	{
		get
		{
			return (KpiValue)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public int Add(KpiValue value)
	{
		return base.List.Add(value);
	}

	public int IndexOf(KpiValue value)
	{
		return base.List.IndexOf(value);
	}

	public void Insert(int index, KpiValue value)
	{
		base.List.Insert(index, value);
	}

	public void Remove(KpiValue value)
	{
		base.List.Remove(value);
	}

	public bool Contains(KpiValue value)
	{
		return base.List.Contains(value);
	}

	public void AddRange(ICollection c)
	{
		base.InnerList.AddRange(c);
	}

	public virtual object Clone()
	{
		KpiValueCollection kpiValueCollection = new KpiValueCollection();
		foreach (KpiValue inner in base.InnerList)
		{
			kpiValueCollection.Add((KpiValue)inner.Clone());
		}
		return kpiValueCollection;
	}

	public virtual void CopyTo(KpiValueCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((KpiValue)base.InnerList[i]);
		}
	}
}
