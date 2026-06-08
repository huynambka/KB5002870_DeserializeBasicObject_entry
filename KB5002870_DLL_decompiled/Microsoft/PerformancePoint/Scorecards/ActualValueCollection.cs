using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(KpiMeasureValue))]
[Serializable]
public class ActualValueCollection : CollectionBase, ICloneable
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

	public KpiMeasureValue this[string name]
	{
		get
		{
			IEnumerator enumerator = GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					KpiMeasureValue kpiMeasureValue = (KpiMeasureValue)enumerator.Current;
					if (string.Compare(kpiMeasureValue.Name, name, StringComparison.Ordinal) == 0)
					{
						return kpiMeasureValue;
					}
				}
			}
			finally
			{
				IDisposable disposable = enumerator as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			return null;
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
		ActualValueCollection actualValueCollection = new ActualValueCollection();
		foreach (KpiMeasureValue inner in base.InnerList)
		{
			actualValueCollection.Add((KpiMeasureValue)inner.Clone());
		}
		return actualValueCollection;
	}

	public virtual void CopyTo(ActualValueCollection list, int index)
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

	public virtual void Validate()
	{
		foreach (KpiMeasureValue inner in base.InnerList)
		{
			inner?.Validate();
		}
	}
}
