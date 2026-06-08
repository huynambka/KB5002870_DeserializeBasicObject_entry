using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(RepositoryLocation))]
[Serializable]
public class RepositoryLocationCollection : CollectionBase, ICloneable
{
	public RepositoryLocation this[int index]
	{
		get
		{
			return (RepositoryLocation)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public int Add(RepositoryLocation value)
	{
		return base.List.Add(value);
	}

	public int IndexOf(RepositoryLocation value)
	{
		return base.List.IndexOf(value);
	}

	public void Insert(int index, RepositoryLocation value)
	{
		base.List.Insert(index, value);
	}

	public void Remove(RepositoryLocation value)
	{
		base.List.Remove(value);
	}

	public bool Contains(RepositoryLocation value)
	{
		return base.List.Contains(value);
	}

	public void AddRange(ICollection c)
	{
		base.InnerList.AddRange(c);
	}

	public virtual object Clone()
	{
		RepositoryLocationCollection repositoryLocationCollection = new RepositoryLocationCollection();
		foreach (RepositoryLocation inner in base.InnerList)
		{
			repositoryLocationCollection.Add(inner.Clone());
		}
		return repositoryLocationCollection;
	}

	public virtual void CopyTo(RepositoryLocationCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((RepositoryLocation)base.InnerList[i]);
		}
	}

	public virtual void Validate()
	{
		foreach (RepositoryLocation inner in base.InnerList)
		{
		}
	}
}
