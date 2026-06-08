using System;
using System.Collections.Concurrent;
using System.Threading;

namespace Microsoft.Office.Project.Server.Utility;

public class LazySet<TKey, TValue>
{
	private object modifySetLock = new object();

	private ConcurrentDictionary<TKey, TValue> set = new ConcurrentDictionary<TKey, TValue>();

	public TValue GetValue(TKey key, Func<TValue> instanceFactory)
	{
		if (!set.TryGetValue(key, out var value))
		{
			lock (modifySetLock)
			{
				if (!set.TryGetValue(key, out value))
				{
					value = instanceFactory();
					Thread.MemoryBarrier();
					if (!set.TryAdd(key, value))
					{
						throw new InvalidOperationException("LazySet failed to add a newly created instance to the set.");
					}
				}
			}
		}
		return value;
	}

	public bool TryGetValueIfCreated(TKey key, out TValue value)
	{
		return set.TryGetValue(key, out value);
	}

	public void RemoveValue(TKey key, TValue value)
	{
		TValue value2 = default(TValue);
		if (!set.TryGetValue(key, out value2))
		{
			return;
		}
		object obj = value2;
		if (!value.Equals(obj))
		{
			return;
		}
		lock (modifySetLock)
		{
			value2 = default(TValue);
			if (set.TryGetValue(key, out value2))
			{
				object obj2 = value2;
				if (value.Equals(obj2))
				{
					set.TryRemove(key, out value2);
				}
			}
		}
	}

	public void Clear()
	{
		lock (modifySetLock)
		{
			set.Clear();
		}
	}
}
