using System;
using System.Diagnostics;
using System.Threading;

namespace Cobalt;

public class ReaderWriterLock : IReaderWriterLock, IDisposable
{
	private class SPReaderWriterLockScope : IDisposable
	{
		private ReaderWriterLock m_Lock;

		private bool m_IsReaderLock;

		private bool m_IsUpgradable;

		private bool m_Disposed;

		private Stopwatch m_Stopwatch;

		public SPReaderWriterLockScope(ReaderWriterLock myLock, bool isReaderLock, bool isUpgradable)
		{
			m_IsReaderLock = isReaderLock;
			m_IsUpgradable = isUpgradable;
			m_Lock = myLock;
			if (m_Lock.LogDuration >= 0)
			{
				m_Stopwatch = new Stopwatch();
				m_Stopwatch.Start();
			}
		}

		public void Dispose()
		{
			if (m_Disposed)
			{
				return;
			}
			if (m_IsReaderLock)
			{
				if (m_IsUpgradable)
				{
					m_Lock.m_Lock.ExitUpgradeableReadLock();
				}
				else
				{
					m_Lock.m_Lock.ExitReadLock();
				}
			}
			else
			{
				m_Lock.m_Lock.ExitWriteLock();
			}
			if (m_Lock.LogDuration >= 0)
			{
				m_Stopwatch.Stop();
			}
			m_Disposed = true;
			GC.SuppressFinalize(this);
		}
	}

	private const int DefaultTimeOut = 300000;

	private ReaderWriterLockSlim m_Lock;

	private string m_LockName;

	internal int TimeOut { get; set; }

	internal int LogDuration { get; set; }

	public bool IsReaderLockHeld => m_Lock.IsReadLockHeld;

	public bool IsWriterLockHeld => m_Lock.IsWriteLockHeld;

	internal string Name => m_LockName;

	public ReaderWriterLock(string lockName)
		: this(lockName, 300000, LockRecursionPolicy.NoRecursion, -1)
	{
	}

	public ReaderWriterLock(string lockName, LockRecursionPolicy recursionPolicy, int logDuration)
		: this(lockName, 300000, recursionPolicy, logDuration)
	{
	}

	public ReaderWriterLock(string lockName, int timeOut, LockRecursionPolicy recursionPolicy)
		: this(lockName, timeOut, recursionPolicy, -1)
	{
	}

	private ReaderWriterLock(string lockName, int timeOut, LockRecursionPolicy recursionPolicy, int logDuration)
	{
		m_LockName = lockName;
		LogDuration = logDuration;
		m_Lock = new ReaderWriterLockSlim(recursionPolicy);
		TimeOut = timeOut;
	}

	public static IReaderWriterLock Create(string lockName)
	{
		return new ReaderWriterLock(lockName);
	}

	public static IReaderWriterLock Create(string lockName, int timeOut, LockRecursionPolicy recursionPolicy)
	{
		return new ReaderWriterLock(lockName, timeOut, recursionPolicy);
	}

	public IDisposable AcquireReaderLock()
	{
		return AcquireLock(readerLock: true, upgradable: false);
	}

	public IDisposable AcquireUpgradableReaderLock()
	{
		return AcquireLock(readerLock: true, upgradable: true);
	}

	public IDisposable AcquireWriterLock()
	{
		return AcquireLock(readerLock: false, upgradable: false);
	}

	public void Dispose()
	{
		if (m_Lock != null)
		{
			m_Lock.Dispose();
			m_Lock = null;
			GC.SuppressFinalize(this);
		}
	}

	internal IDisposable AcquireLock(bool readerLock, bool upgradable)
	{
		Stopwatch stopwatch = null;
		if (LogDuration >= 0)
		{
			stopwatch = new Stopwatch();
			stopwatch.Start();
		}
		bool flag = false;
		SPReaderWriterLockScope result = null;
		try
		{
			flag = ((!readerLock) ? m_Lock.TryEnterWriteLock(TimeOut) : ((!upgradable) ? m_Lock.TryEnterReadLock(TimeOut) : m_Lock.TryEnterUpgradeableReadLock(TimeOut)));
			if (!flag)
			{
				throw new TimeoutException();
			}
		}
		finally
		{
			if (flag)
			{
				result = new SPReaderWriterLockScope(this, readerLock, upgradable);
			}
			stopwatch?.Stop();
		}
		return result;
	}
}
