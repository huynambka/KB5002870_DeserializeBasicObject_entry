using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(RepositoryList))]
[Serializable]
public class RepositoryListCollection : CollectionBase, ICloneable
{
	public RepositoryList this[int index]
	{
		get
		{
			return (RepositoryList)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public RepositoryList this[Guid listId]
	{
		get
		{
			IEnumerator enumerator = GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					RepositoryList repositoryList = (RepositoryList)enumerator.Current;
					if (repositoryList.ListId == listId)
					{
						return repositoryList;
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

	public int Add(RepositoryList value)
	{
		return base.List.Add(value);
	}

	public int IndexOf(RepositoryList value)
	{
		return base.List.IndexOf(value);
	}

	public void Insert(int index, RepositoryList value)
	{
		base.List.Insert(index, value);
	}

	public void Remove(RepositoryList value)
	{
		base.List.Remove(value);
	}

	public bool Contains(RepositoryList value)
	{
		return base.List.Contains(value);
	}

	public void AddRange(ICollection c)
	{
		base.InnerList.AddRange(c);
	}

	public virtual object Clone()
	{
		RepositoryListCollection repositoryListCollection = new RepositoryListCollection();
		foreach (RepositoryList inner in base.InnerList)
		{
			repositoryListCollection.Add(inner.Clone());
		}
		return repositoryListCollection;
	}

	public virtual void CopyTo(RepositoryListCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((RepositoryList)base.InnerList[i]);
		}
	}

	public virtual void Validate()
	{
		foreach (RepositoryList inner in base.InnerList)
		{
		}
	}
}
