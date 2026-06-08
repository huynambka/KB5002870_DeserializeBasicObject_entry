using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(TupleNode))]
[Serializable]
public class TupleNodeCollection : CollectionBase, ICloneable
{
	public TupleNode this[int index]
	{
		get
		{
			return (TupleNode)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public static TupleNodeCollection FromArray(TupleNode[] array)
	{
		TupleNodeCollection tupleNodeCollection = new TupleNodeCollection();
		tupleNodeCollection.AddRange(array);
		return tupleNodeCollection;
	}

	public int Add(TupleNode value)
	{
		return base.List.Add(value);
	}

	public int IndexOf(TupleNode value)
	{
		return base.List.IndexOf(value);
	}

	public void Insert(int index, TupleNode value)
	{
		base.List.Insert(index, value);
	}

	public void Remove(TupleNode value)
	{
		base.List.Remove(value);
	}

	public bool Contains(TupleNode value)
	{
		return base.List.Contains(value);
	}

	public void AddRange(ICollection c)
	{
		base.InnerList.AddRange(c);
	}

	public virtual object Clone()
	{
		TupleNodeCollection tupleNodeCollection = new TupleNodeCollection();
		foreach (TupleNode inner in base.InnerList)
		{
			tupleNodeCollection.Add((TupleNode)inner.Clone());
		}
		return tupleNodeCollection;
	}

	public virtual void CopyTo(TupleNodeCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((TupleNode)base.InnerList[i]);
		}
	}

	public virtual void Validate()
	{
		foreach (TupleNode inner in base.InnerList)
		{
			inner?.Validate();
		}
	}

	public static TupleNodeCollection FromMemberNodeCollection(MemberNodeCollection memberNodes)
	{
		TupleNodeCollection tupleNodeCollection = new TupleNodeCollection();
		if (memberNodes != null)
		{
			foreach (MemberNode memberNode in memberNodes)
			{
				tupleNodeCollection.Add(TupleNode.FromMemberNode(memberNode));
			}
		}
		return tupleNodeCollection;
	}
}
