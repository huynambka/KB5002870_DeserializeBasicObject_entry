using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(Comment))]
[Serializable]
public class CommentCollection : CollectionBase, ICloneable, ISortableCollection, IList, ICollection, IEnumerable
{
	public virtual Comment this[int index]
	{
		get
		{
			return base.InnerList[index] as Comment;
		}
		set
		{
			base.InnerList[index] = value;
		}
	}

	public virtual object Clone()
	{
		CommentCollection commentCollection = new CommentCollection();
		foreach (Comment inner in base.InnerList)
		{
			commentCollection.Add((Comment)inner.Clone());
		}
		return commentCollection;
	}

	public virtual void Add(Comment value)
	{
		if (value != null)
		{
			int num = IndexOfGuid(value.Guid);
			if (-1 != num)
			{
				RemoveAt(num);
				Insert(num, value);
			}
			else
			{
				base.InnerList.Add(value);
			}
		}
	}

	public virtual int IndexOfGuid(Guid guid)
	{
		for (int i = 0; i < base.InnerList.Count; i++)
		{
			if (((Comment)base.InnerList[i]).Guid == guid)
			{
				return i;
			}
		}
		return -1;
	}

	public virtual Comment ItemAt(int index)
	{
		return base.InnerList[index] as Comment;
	}

	public virtual int IndexOf(Comment value)
	{
		return base.InnerList.IndexOf(value);
	}

	public virtual void AddRange(ICollection collection)
	{
		base.InnerList.AddRange(collection);
	}

	public virtual void Insert(int index, Comment value)
	{
		base.InnerList.Insert(index, value);
	}

	public virtual bool Contains(Comment value)
	{
		return base.InnerList.Contains(value);
	}

	public virtual void Remove(Comment value)
	{
		base.InnerList.Remove(value);
	}

	public virtual void CopyTo(CommentCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((Comment)base.InnerList[i]);
		}
	}

	public virtual void Sort()
	{
		base.InnerList.Sort(new DefaultCommentComparer());
	}

	public virtual void Sort(IComparer comparer)
	{
		base.InnerList.Sort(comparer);
	}
}
