using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(NamedSet))]
[Serializable]
public class NamedSetCollection : CollectionBase, ICloneable
{
	public virtual NamedSet this[int index]
	{
		get
		{
			return base.InnerList[index] as NamedSet;
		}
		set
		{
			base.InnerList[index] = value;
		}
	}

	public virtual object Clone()
	{
		NamedSetCollection namedSetCollection = new NamedSetCollection();
		foreach (NamedSet inner in base.InnerList)
		{
			namedSetCollection.Add((NamedSet)inner.Clone());
		}
		return namedSetCollection;
	}

	public virtual void Add(NamedSet value)
	{
		base.InnerList.Add(value);
	}

	public virtual NamedSet ItemAt(int index)
	{
		return base.InnerList[index] as NamedSet;
	}

	public virtual int IndexOf(NamedSet value)
	{
		return base.InnerList.IndexOf(value);
	}

	public virtual void AddRange(ICollection collection)
	{
		if (collection == null)
		{
			return;
		}
		foreach (NamedSet item in collection)
		{
			Add(item);
		}
	}

	public virtual void Insert(int index, NamedSet value)
	{
		base.InnerList.Insert(index, value);
	}

	public virtual bool Contains(NamedSet value)
	{
		return base.InnerList.Contains(value);
	}

	public virtual void Remove(NamedSet value)
	{
		base.InnerList.Remove(value);
	}

	public virtual void CopyTo(NamedSetCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((NamedSet)base.InnerList[i]);
		}
	}
}
