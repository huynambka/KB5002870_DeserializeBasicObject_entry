using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(MemberNode))]
[Serializable]
public class MemberNodeCollection : CollectionBase, ICloneable
{
	public MemberNode this[int index]
	{
		get
		{
			return (MemberNode)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public static MemberNodeCollection FromArray(MemberNode[] array)
	{
		MemberNodeCollection memberNodeCollection = new MemberNodeCollection();
		memberNodeCollection.AddRange(array);
		return memberNodeCollection;
	}

	public int Add(MemberNode value)
	{
		return base.List.Add(value);
	}

	public int IndexOf(MemberNode value)
	{
		return base.List.IndexOf(value);
	}

	public void Insert(int index, MemberNode value)
	{
		base.List.Insert(index, value);
	}

	public void Remove(MemberNode value)
	{
		base.List.Remove(value);
	}

	public bool Contains(MemberNode value)
	{
		return base.List.Contains(value);
	}

	public void AddRange(ICollection c)
	{
		base.InnerList.AddRange(c);
	}

	public virtual object Clone()
	{
		MemberNodeCollection memberNodeCollection = new MemberNodeCollection();
		foreach (MemberNode inner in base.InnerList)
		{
			memberNodeCollection.Add((MemberNode)inner.Clone());
		}
		return memberNodeCollection;
	}

	public virtual void CopyTo(MemberNodeCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((MemberNode)base.InnerList[i]);
		}
	}

	public virtual void Validate()
	{
		foreach (MemberNode inner in base.InnerList)
		{
			inner?.Validate();
		}
	}
}
