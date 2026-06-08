using System;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.OData.Edm;

internal sealed class Memoizer<TArg, TResult>
{
	private class Result
	{
		private TResult value;

		private Func<TResult> createValueDelegate;

		internal Result(Func<TResult> createValueDelegate)
		{
			this.createValueDelegate = createValueDelegate;
		}

		internal TResult GetValue()
		{
			if (createValueDelegate == null)
			{
				return value;
			}
			lock (this)
			{
				if (createValueDelegate == null)
				{
					return value;
				}
				value = createValueDelegate();
				createValueDelegate = null;
				return value;
			}
		}
	}

	private sealed class ReaderWriterLockSlim
	{
		private object readerWriterLock = new object();

		internal void EnterReadLock()
		{
			Monitor.Enter(readerWriterLock);
		}

		internal void EnterWriteLock()
		{
			Monitor.Enter(readerWriterLock);
		}

		internal void ExitReadLock()
		{
			Monitor.Exit(readerWriterLock);
		}

		internal void ExitWriteLock()
		{
			Monitor.Exit(readerWriterLock);
		}
	}

	private readonly Func<TArg, TResult> function;

	private readonly Dictionary<TArg, Result> resultCache;

	private readonly ReaderWriterLockSlim slimLock;

	internal Memoizer(Func<TArg, TResult> function, IEqualityComparer<TArg> argComparer)
	{
		this.function = function;
		resultCache = new Dictionary<TArg, Result>(argComparer);
		slimLock = new ReaderWriterLockSlim();
	}

	internal TResult Evaluate(TArg arg)
	{
		slimLock.EnterReadLock();
		bool flag;
		Result value;
		try
		{
			flag = resultCache.TryGetValue(arg, out value);
		}
		finally
		{
			slimLock.ExitReadLock();
		}
		if (!flag)
		{
			slimLock.EnterWriteLock();
			try
			{
				if (!resultCache.TryGetValue(arg, out value))
				{
					value = new Result(() => function(arg));
					resultCache.Add(arg, value);
				}
			}
			finally
			{
				slimLock.ExitWriteLock();
			}
		}
		return value.GetValue();
	}
}
