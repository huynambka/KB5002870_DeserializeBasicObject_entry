using System;
using System.Collections.Concurrent;

namespace Microsoft.Office.Web.Common.Util;

public class BasicObjectPoolForLoggingUtilities<T> : IObjectPool<T> where T : IDisposable, new()
{
	private readonly ConcurrentBag<T> _pool = new ConcurrentBag<T>();

	public T Rent()
	{
		if (_pool.TryTake(out var result))
		{
			return result;
		}
		return new T();
	}

	public void Return(T obj)
	{
		_pool.Add(obj);
	}
}
