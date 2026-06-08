using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(ReportViewReference))]
[Serializable]
public class ReportViewReferenceCollection : CollectionBase
{
	public virtual ReportViewReference this[int index]
	{
		get
		{
			return base.InnerList[index] as ReportViewReference;
		}
		set
		{
			base.InnerList[index] = value;
		}
	}

	public virtual void Add(ReportViewReference value)
	{
		base.InnerList.Add(value);
	}

	public virtual ReportViewReference ItemAt(int index)
	{
		return base.InnerList[index] as ReportViewReference;
	}

	public virtual int IndexOf(ReportViewReference value)
	{
		return base.InnerList.IndexOf(value);
	}

	public virtual void AddRange(ICollection collection)
	{
		base.InnerList.AddRange(collection);
	}

	public virtual void Insert(int index, ReportViewReference value)
	{
		base.InnerList.Insert(index, value);
	}

	public virtual bool Contains(ReportViewReference value)
	{
		return base.InnerList.Contains(value);
	}

	public virtual void Remove(ReportViewReference value)
	{
		base.InnerList.Remove(value);
	}

	public virtual void CopyTo(ReportViewReferenceCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((ReportViewReference)base.InnerList[i]);
		}
	}
}
