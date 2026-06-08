using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading;

namespace Microsoft.Office.Web.Common;

public sealed class OrderedLock
{
	private sealed class OrderedLockState : IDisposable
	{
		private readonly OrderedLock _orderedLock;

		private readonly TimerThresholdLogger _timerThresholdLogger;

		public OrderedLockState(string owner, string caller, OrderedLock orderedLock)
		{
			_orderedLock = orderedLock;
			string message = string.Format(CultureInfo.InvariantCulture, "{0}.{1} OrderedLock hold time.", new object[2] { owner, caller });
			_timerThresholdLogger = new TimerThresholdLogger(message);
		}

		public void Dispose()
		{
			_orderedLock.ReleaseLock();
			_timerThresholdLogger.Dispose();
			GC.SuppressFinalize(this);
		}
	}

	private class LockInfo
	{
		public OrderedLock OrderedLock { get; set; }

		public StackTrace StackTrace { get; set; }

		public LockInfo(OrderedLock orderedlock, StackTrace trace)
		{
			OrderedLock = orderedlock;
			StackTrace = trace;
		}
	}

	private readonly object _lock = new object();

	private readonly ILockOrder _order;

	private readonly string _owner;

	private OrderedLock()
	{
	}

	public OrderedLock(ILockOrder order)
		: this(order, order.ToString())
	{
	}

	public OrderedLock(ILockOrder order, string owner)
	{
		_order = order;
		_owner = owner;
	}

	public IDisposable AcquireLock()
	{
		return AcquireLock(-1, string.Empty);
	}

	public IDisposable AcquireLock(string caller)
	{
		return AcquireLock(-1, caller);
	}

	public IDisposable AcquireLock(int millisecondsTimeout)
	{
		return AcquireLock(millisecondsTimeout, string.Empty);
	}

	public IDisposable AcquireLock(int millisecondsTimeout, string caller)
	{
		Thread.BeginThreadAffinity();
		Thread.BeginCriticalRegion();
		bool flag = false;
		try
		{
			using (new TimerThresholdLogger(string.Format(CultureInfo.InvariantCulture, "{0}.{1} OrderedLock acquire time.", new object[2] { _owner, caller })))
			{
				flag = Monitor.TryEnter(_lock, millisecondsTimeout);
			}
			if (!flag)
			{
				Log.TraceTag(1681220452u, (LogCategory)684, Log.Level.Error, "failed to acquire lock in {0} ms", millisecondsTimeout);
				throw new TimeoutException("Timeout trying to acquire lock");
			}
		}
		finally
		{
			if (!flag)
			{
				Thread.EndCriticalRegion();
				Thread.EndThreadAffinity();
			}
		}
		return new OrderedLockState(_owner, caller, this);
	}

	public void ReleaseLock()
	{
		try
		{
			Monitor.Exit(_lock);
		}
		finally
		{
			Thread.EndCriticalRegion();
			Thread.EndThreadAffinity();
		}
	}

	[Conditional("DEBUG")]
	private void PushLock()
	{
	}

	[Conditional("DEBUG")]
	private void PopLock()
	{
	}
}
