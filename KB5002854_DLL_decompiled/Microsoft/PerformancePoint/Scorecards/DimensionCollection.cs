using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(Dimension))]
[Serializable]
public class DimensionCollection : CollectionBase, ICloneable
{
	public Dimension this[int index]
	{
		get
		{
			return (Dimension)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public Dimension this[string uniqueName]
	{
		get
		{
			IEnumerator enumerator = GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					Dimension dimension = (Dimension)enumerator.Current;
					if (string.Compare(dimension.UniqueName, uniqueName, StringComparison.Ordinal) == 0)
					{
						return dimension;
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

	public int Add(Dimension value)
	{
		return base.List.Add(value);
	}

	public int IndexOf(Dimension value)
	{
		return base.List.IndexOf(value);
	}

	public void Insert(int index, Dimension value)
	{
		base.List.Insert(index, value);
	}

	public void Remove(Dimension value)
	{
		base.List.Remove(value);
	}

	public bool Contains(Dimension value)
	{
		return base.List.Contains(value);
	}

	public void AddRange(ICollection c)
	{
		base.InnerList.AddRange(c);
	}

	public virtual object Clone()
	{
		DimensionCollection dimensionCollection = new DimensionCollection();
		foreach (Dimension inner in base.InnerList)
		{
			dimensionCollection.Add((Dimension)inner.Clone());
		}
		return dimensionCollection;
	}

	public virtual void CopyTo(DimensionCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((Dimension)base.InnerList[i]);
		}
	}

	public DimensionCollection SortMeasuresFirst()
	{
		DimensionCollection dimensionCollection = new DimensionCollection();
		if (base.List.Count == 0)
		{
			return dimensionCollection;
		}
		int num = 0;
		for (int i = 0; i < base.Count; i++)
		{
			Dimension dimension = this[i];
			bool flag = false;
			if (dimension.IsMeasureDimension)
			{
				dimensionCollection.Insert(num++, dimension);
				continue;
			}
			for (int j = num; j < dimensionCollection.Count; j++)
			{
				if (string.Compare(dimension.DisplayName, dimensionCollection[j].DisplayName, StringComparison.CurrentCulture) <= 0)
				{
					dimensionCollection.Insert(j, dimension);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				dimensionCollection.Add(dimension);
			}
		}
		return dimensionCollection;
	}
}
