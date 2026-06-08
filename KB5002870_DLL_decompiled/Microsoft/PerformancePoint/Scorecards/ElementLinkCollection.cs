using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(ElementLink))]
[Serializable]
public class ElementLinkCollection : CollectionBase
{
	public ElementLink this[int index]
	{
		get
		{
			return (ElementLink)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public int Add(ElementLink value)
	{
		return base.List.Add(value);
	}

	public int IndexOf(ElementLink value)
	{
		return base.List.IndexOf(value);
	}

	public void Insert(int index, ElementLink value)
	{
		base.List.Insert(index, value);
	}

	public void Remove(ElementLink value)
	{
		base.List.Remove(value);
	}

	public bool Contains(ElementLink value)
	{
		return base.List.Contains(value);
	}

	public void AddRange(ICollection c)
	{
		base.InnerList.AddRange(c);
	}

	public virtual void CopyTo(ElementLinkCollection list, int index)
	{
		if (list != null)
		{
			for (int i = index; i < base.InnerList.Count; i++)
			{
				list.Add((ElementLink)base.InnerList[i]);
			}
		}
	}
}
