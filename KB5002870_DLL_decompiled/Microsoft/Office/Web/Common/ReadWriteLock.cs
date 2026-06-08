using System;
using System.Globalization;
using System.Threading;

namespace Microsoft.Office.Web.Common;

public sealed class ReadWriteLock : IDisposable
{
	private sealed class ReadWriteLockState : IDisposable
	{
		private readonly ReadWriteLock _readWriteLock;

		private readonly LockType _lockType;

		private readonly TimerThresholdLogger _timerThresholdLogger;

		private bool m_fDisposed;

		public ReadWriteLockState(string owner, string caller, ReadWriteLock readWriteLock, LockType lockType)
		{
			_readWriteLock = readWriteLock;
			_lockType = lockType;
			string message = string.Format(CultureInfo.InvariantCulture, "{0}.{1} ReadWriteLock hold time.", new object[2] { owner, caller });
			_timerThresholdLogger = new TimerThresholdLogger(message);
		}

		public void Dispose()
		{
			Dispose(fDisposing: true);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool fDisposing)
		{
			if (m_fDisposed)
			{
				return;
			}
			if (fDisposing)
			{
				switch (_lockType)
				{
				case LockType.Read:
					_readWriteLock.ExitReadLock();
					break;
				case LockType.Write:
					_readWriteLock.ExitWriteLock();
					break;
				case LockType.UpgradeableRead:
					_readWriteLock.ExitUpgradeableReadLock();
					break;
				}
				_timerThresholdLogger.Dispose();
			}
			m_fDisposed = true;
		}
	}

	private enum LockType
	{
		Read,
		Write,
		UpgradeableRead
	}

	private readonly ReaderWriterLockSlim _lock = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);

	private readonly string _owner;

	public ReadWriteLock(string owner)
	{
		_owner = owner;
	}

	public void Dispose()
	{
		_lock.Dispose();
		GC.SuppressFinalize(this);
	}

	private IDisposable AcquireLockInternal(string caller, LockType lockType, int millisecondsTimeout)
	{
		bool flag = false;
		switch (lockType)
		{
		case LockType.Read:
			using (new TimerThresholdLogger(string.Format(CultureInfo.InvariantCulture, "{0}.{1} ReadWriteLock acquire time for read.", new object[2] { _owner, caller })))
			{
				flag = _lock.TryEnterReadLock(millisecondsTimeout);
			}
			break;
		case LockType.Write:
			using (new TimerThresholdLogger(string.Format(CultureInfo.InvariantCulture, "{0}.{1} ReadWriteLock acquire time for write.", new object[2] { _owner, caller })))
			{
				flag = _lock.TryEnterWriteLock(millisecondsTimeout);
			}
			break;
		case LockType.UpgradeableRead:
			using (new TimerThresholdLogger(string.Format(CultureInfo.InvariantCulture, "{0}.{1} ReadWriteLock acquire time for UpgradeableRead.", new object[2] { _owner, caller })))
			{
				flag = _lock.TryEnterUpgradeableReadLock(millisecondsTimeout);
			}
			break;
		default:
			Log.TraceTag(669589u, (LogCategory)385, Log.Level.Error, "{0}. {1} Invalid lock type", _owner, caller);
			break;
		}
		if (!flag)
		{
			Log.TraceTag(1735538026u, (LogCategory)385, Log.Level.Error, "failed to acquire lock {0}.{1} in {2} ms", _owner, caller, millisecondsTimeout);
			throw new TimeoutException("Timeout trying to acquire lock");
		}
		return new ReadWriteLockState(_owner, caller, this, lockType);
	}

	public IDisposable AcquireReadLock()
	{
		return AcquireLockInternal(string.Empty, LockType.Read, -1);
	}

	public IDisposable AcquireReadLock(int millisecondsTimeout)
	{
		return AcquireLockInternal(string.Empty, LockType.Read, millisecondsTimeout);
	}

	public IDisposable AcquireReadLock(string caller)
	{
		return AcquireLockInternal(caller, LockType.Read, -1);
	}

	public IDisposable AcquireReadLock(string caller, int millisecondsTimeout)
	{
		return AcquireLockInternal(caller, LockType.Read, millisecondsTimeout);
	}

	public IDisposable AcquireWriteLock()
	{
		return AcquireLockInternal(string.Empty, LockType.Write, -1);
	}

	public IDisposable AcquireWriteLock(int millisecondsTimeout)
	{
		return AcquireLockInternal(string.Empty, LockType.Write, millisecondsTimeout);
	}

	public IDisposable AcquireWriteLock(string caller)
	{
		return AcquireLockInternal(caller, LockType.Write, -1);
	}

	public IDisposable AcquireWriteLock(string caller, int millisecondsTimeout)
	{
		return AcquireLockInternal(caller, LockType.Write, millisecondsTimeout);
	}

	public IDisposable AcquireUpgradeableReadLock()
	{
		return AcquireLockInternal(string.Empty, LockType.UpgradeableRead, -1);
	}

	public IDisposable AcquireUpgradeableReadLock(int millisecondsTimeout)
	{
		return AcquireLockInternal(string.Empty, LockType.UpgradeableRead, millisecondsTimeout);
	}

	public IDisposable AcquireUpgradeableReadLock(string caller)
	{
		return AcquireLockInternal(caller, LockType.UpgradeableRead, -1);
	}

	public IDisposable AcquireUpgradeableReadLock(string caller, int millisecondsTimeout)
	{
		return AcquireLockInternal(caller, LockType.UpgradeableRead, millisecondsTimeout);
	}

	public void ExitUpgradeableReadLock()
	{
		_lock.ExitUpgradeableReadLock();
	}

	public void ExitWriteLock()
	{
		_lock.ExitWriteLock();
	}

	public void ExitReadLock()
	{
		_lock.ExitReadLock();
	}
}
