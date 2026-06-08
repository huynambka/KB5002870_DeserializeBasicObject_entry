using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Cobalt.Base.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(CollectionDebugView<>))]
public abstract class ListBase<TResult> : IList<TResult>, ICollection<TResult>, IEnumerable<TResult>, IEnumerable
{
	public abstract int Count { get; }

	public virtual bool IsReadOnly => true;

	public abstract TResult this[int index] { get; set; }

	public abstract IEnumerator<TResult> GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public virtual void Add(TResult item)
	{
		throw new NotSupportedException("Collection is R/O");
	}

	public virtual void Clear()
	{
		throw new NotSupportedException("Collection is R/O");
	}

	public virtual bool Contains(TResult item)
	{
		return this.Any((TResult iter) => EqualityComparer<TResult>.Default.Equals(iter, item));
	}

	public virtual void CopyTo(TResult[] array, int arrayIndex)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (arrayIndex < 0)
		{
			throw new ArgumentOutOfRangeException("arrayIndex");
		}
		checked
		{
			if (arrayIndex + Count > array.Length)
			{
				throw new ArgumentException();
			}
			using IEnumerator<TResult> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				TResult current = enumerator.Current;
				array[arrayIndex++] = current;
			}
		}
	}

	public virtual bool Remove(TResult item)
	{
		throw new NotSupportedException("Collection is R/O");
	}

	public virtual int IndexOf(TResult item)
	{
		int num = 0;
		using (IEnumerator<TResult> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				TResult current = enumerator.Current;
				if (EqualityComparer<TResult>.Default.Equals(current, item))
				{
					return num;
				}
				num = checked(num + 1);
			}
		}
		return -1;
	}

	public virtual void Insert(int index, TResult item)
	{
		throw new NotSupportedException("Collection is R/O");
	}

	public virtual void RemoveAt(int index)
	{
		throw new NotSupportedException("Collection is R/O");
	}

	public IList<TResult> AsReadOnly()
	{
		if (IsReadOnly)
		{
			return this;
		}
		return new ReadOnlyList<TResult>(this);
	}
}
