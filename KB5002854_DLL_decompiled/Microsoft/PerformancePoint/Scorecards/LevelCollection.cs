using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(Level))]
[Serializable]
public class LevelCollection : CollectionBase, ICloneable
{
	public Level this[int index]
	{
		get
		{
			return (Level)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public Level this[string uniqueName]
	{
		get
		{
			IEnumerator enumerator = GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					Level level = (Level)enumerator.Current;
					if (string.Compare(level.UniqueName, uniqueName, StringComparison.Ordinal) == 0)
					{
						return level;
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

	public int Add(Level value)
	{
		return base.List.Add(value);
	}

	public int IndexOf(Level value)
	{
		return base.List.IndexOf(value);
	}

	public void Insert(int index, Level value)
	{
		base.List.Insert(index, value);
	}

	public void Remove(Level value)
	{
		base.List.Remove(value);
	}

	public bool Contains(Level value)
	{
		return base.List.Contains(value);
	}

	public void AddRange(ICollection c)
	{
		base.InnerList.AddRange(c);
	}

	public virtual object Clone()
	{
		LevelCollection levelCollection = new LevelCollection();
		foreach (Level inner in base.InnerList)
		{
			levelCollection.Add((Level)inner.Clone());
		}
		return levelCollection;
	}

	public virtual void CopyTo(LevelCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((Level)base.InnerList[i]);
		}
	}
}
