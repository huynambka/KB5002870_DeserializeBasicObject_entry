using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(Guid))]
[Serializable]
public class GuidCollection : CollectionBase, ICloneable
{
	public Guid this[int index]
	{
		get
		{
			return (Guid)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public int Add(Guid value)
	{
		return base.List.Add(value);
	}

	public void AddRange(ICollection c)
	{
		base.InnerList.AddRange(c);
	}

	public int IndexOf(Guid value)
	{
		for (int i = 0; i < base.List.Count; i++)
		{
			if ((Guid)base.List[i] == value)
			{
				return i;
			}
		}
		return -1;
	}

	public void Insert(int index, Guid value)
	{
		base.List.Insert(index, value);
	}

	public void Remove(Guid value)
	{
		base.List.Remove(value);
	}

	public bool Contains(Guid value)
	{
		return base.List.Contains(value);
	}

	public virtual object Clone()
	{
		GuidCollection guidCollection = new GuidCollection();
		foreach (Guid inner in base.InnerList)
		{
			guidCollection.Add(new Guid(inner.ToByteArray()));
		}
		return guidCollection;
	}

	public virtual void CopyTo(GuidCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((Guid)base.InnerList[i]);
		}
	}
}
