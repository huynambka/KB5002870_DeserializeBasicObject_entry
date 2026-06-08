using System;
using System.Collections;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(Diff))]
[Serializable]
public class DiffCollection : CollectionBase, ICloneable
{
	public virtual Diff this[int index]
	{
		get
		{
			return base.InnerList[index] as Diff;
		}
		set
		{
			base.InnerList[index] = value;
		}
	}

	public virtual object Clone()
	{
		DiffCollection diffCollection = new DiffCollection();
		foreach (Diff inner in base.InnerList)
		{
			diffCollection.Add((Diff)inner.Clone());
		}
		return diffCollection;
	}

	public virtual void Add(Diff value)
	{
		base.InnerList.Add(value);
	}

	public virtual void Add(Diff value, string prefix)
	{
		if (value != null)
		{
			value.FieldChanged = prefix + "_" + value.FieldChanged;
			base.InnerList.Add(value);
		}
	}

	public virtual Diff ItemAt(int index)
	{
		return base.InnerList[index] as Diff;
	}

	public virtual int IndexOf(Diff value)
	{
		return base.InnerList.IndexOf(value);
	}

	public virtual void AddRange(ICollection collection)
	{
		if (collection == null)
		{
			return;
		}
		foreach (Diff item in collection)
		{
			Add(item);
		}
	}

	public virtual void AddRange(ICollection collection, string prefix)
	{
		if (collection == null)
		{
			return;
		}
		foreach (Diff item in collection)
		{
			item.FieldChanged = prefix + "_" + item.FieldChanged;
			Add(item);
		}
	}

	internal virtual void AddRangeWithFormat(ICollection collection, string format)
	{
		foreach (Diff item in collection)
		{
			item.FieldChanged = string.Format(CultureInfo.CurrentCulture, format, new object[1] { item.FieldChanged });
			Add(item);
		}
	}

	public virtual void Insert(int index, Diff value)
	{
		base.InnerList.Insert(index, value);
	}

	public virtual bool Contains(Diff value)
	{
		return base.InnerList.Contains(value);
	}

	public virtual void Remove(Diff value)
	{
		base.InnerList.Remove(value);
	}

	public virtual void CopyTo(DiffCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((Diff)base.InnerList[i]);
		}
	}

	public virtual void Sort()
	{
		base.InnerList.Sort(new DefaultDiffComparer());
	}

	public virtual void Sort(IComparer comparer)
	{
		base.InnerList.Sort(comparer);
	}
}
