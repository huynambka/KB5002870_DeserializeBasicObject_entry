using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Utilities;

internal class ThreadSafeList<T> : ThreadSafeCollection<T>, IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	protected IList<T> List => (IList<T>)base.Collection;

	public T this[int index]
	{
		get
		{
			T value = default(T);
			PerformReadOperation(delegate
			{
				value = List[index];
			});
			return value;
		}
		set
		{
			PerformWriteOperation(delegate
			{
				List[index] = value;
			});
		}
	}

	public ThreadSafeList()
		: this(0)
	{
	}

	public ThreadSafeList(int capacity)
		: this(capacity, -1)
	{
	}

	public ThreadSafeList(int capacity, int timeOut)
		: base((ICollection<T>)new List<T>(capacity), timeOut)
	{
	}

	public ThreadSafeList(IList<T> list)
		: this(list, -1)
	{
	}

	public ThreadSafeList(IList<T> list, int timeOut)
		: base((ICollection<T>)list, timeOut)
	{
	}

	public int IndexOf(T value)
	{
		int index = -1;
		PerformReadOperation(delegate
		{
			index = List.IndexOf(value);
		});
		return index;
	}

	public void Insert(int index, T value)
	{
		PerformWriteOperation(delegate
		{
			List.Insert(index, value);
		});
	}

	public void RemoveAt(int index)
	{
		PerformWriteOperation(delegate
		{
			List.RemoveAt(index);
		});
	}
}
