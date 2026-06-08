using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(AnnotationComment))]
[Serializable]
public class AnnotationCommentCollection : CollectionBase, ICloneable
{
	public virtual AnnotationComment this[int index]
	{
		get
		{
			return base.InnerList[index] as AnnotationComment;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			base.InnerList[index] = value;
		}
	}

	public virtual object Clone()
	{
		AnnotationCommentCollection annotationCommentCollection = new AnnotationCommentCollection();
		foreach (AnnotationComment inner in base.InnerList)
		{
			annotationCommentCollection.Add((AnnotationComment)inner.Clone());
		}
		return annotationCommentCollection;
	}

	public virtual void Add(AnnotationComment value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		base.InnerList.Add(value);
	}

	public virtual AnnotationComment ItemAt(int index)
	{
		return base.InnerList[index] as AnnotationComment;
	}

	public virtual int IndexOf(AnnotationComment value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		return base.InnerList.IndexOf(value);
	}

	public virtual void AddRange(ICollection collection)
	{
		if (collection == null)
		{
			throw new ArgumentNullException("collection");
		}
		base.InnerList.AddRange(collection);
	}

	public virtual void Insert(int index, AnnotationComment value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		base.InnerList.Insert(index, value);
	}

	public virtual bool Contains(AnnotationComment value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		return base.InnerList.Contains(value);
	}

	public virtual void Remove(AnnotationComment value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		base.InnerList.Remove(value);
	}

	public virtual void CopyTo(AnnotationCommentCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((AnnotationComment)base.InnerList[i]);
		}
	}

	public virtual void Sort()
	{
		base.InnerList.Sort(new AnnotationCommentComparer());
	}

	public virtual void Sort(IComparer comparer)
	{
		base.InnerList.Sort(comparer);
	}
}
