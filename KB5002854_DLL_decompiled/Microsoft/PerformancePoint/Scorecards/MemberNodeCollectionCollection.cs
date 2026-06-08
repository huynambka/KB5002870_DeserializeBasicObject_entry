using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(MemberNode))]
[Serializable]
public class MemberNodeCollectionCollection : CollectionBase, ICloneable
{
	public MemberNodeCollection this[int index]
	{
		get
		{
			return (MemberNodeCollection)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public static MemberNodeCollectionCollection FromArray(MemberNodeCollection[] array)
	{
		MemberNodeCollectionCollection memberNodeCollectionCollection = new MemberNodeCollectionCollection();
		memberNodeCollectionCollection.AddRange(array);
		return memberNodeCollectionCollection;
	}

	public int Add(MemberNodeCollection value)
	{
		return base.List.Add(value);
	}

	public int IndexOf(MemberNodeCollection value)
	{
		return base.List.IndexOf(value);
	}

	public void Insert(int index, MemberNodeCollection value)
	{
		base.List.Insert(index, value);
	}

	public void Remove(MemberNodeCollection value)
	{
		base.List.Remove(value);
	}

	public bool Contains(MemberNodeCollection value)
	{
		return base.List.Contains(value);
	}

	public void AddRange(ICollection c)
	{
		base.InnerList.AddRange(c);
	}

	public virtual object Clone()
	{
		MemberNodeCollectionCollection memberNodeCollectionCollection = new MemberNodeCollectionCollection();
		foreach (MemberNodeCollection inner in base.InnerList)
		{
			memberNodeCollectionCollection.Add((MemberNodeCollection)inner.Clone());
		}
		return memberNodeCollectionCollection;
	}

	public virtual void CopyTo(MemberNodeCollectionCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((MemberNodeCollection)base.InnerList[i]);
		}
	}

	public virtual void Validate()
	{
		foreach (MemberNodeCollection inner in base.InnerList)
		{
			inner?.Validate();
		}
	}
}
