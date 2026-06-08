using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2;

public class LifetimeContainer : ILifetimeContainer, IEnumerable<object>, IEnumerable, IDisposable
{
	private readonly List<object> items = new List<object>();

	public int Count
	{
		get
		{
			lock (items)
			{
				return items.Count;
			}
		}
	}

	public void Add(object item)
	{
		lock (items)
		{
			items.Add(item);
		}
	}

	public bool Contains(object item)
	{
		lock (items)
		{
			return items.Contains(item);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposing)
		{
			return;
		}
		lock (items)
		{
			List<object> list = new List<object>(items);
			list.Reverse();
			foreach (object item in list)
			{
				if (item is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			items.Clear();
		}
	}

	public IEnumerator<object> GetEnumerator()
	{
		return items.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Remove(object item)
	{
		lock (items)
		{
			if (items.Contains(item))
			{
				items.Remove(item);
			}
		}
	}
}
