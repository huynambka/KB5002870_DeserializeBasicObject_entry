using System;
using System.Threading;

namespace Microsoft.Office.Access.Server;

internal sealed class AutoReaderWriterLock : MandatoryUsingObject, IDisposable
{
	internal enum LockState
	{
		Released,
		Reader,
		Writer
	}

	private EcsReaderWriterLock m_lock;

	private LockState m_lockState;

	private LockCookie m_lockCookie;

	private bool m_disposed;

	internal bool IsReaderLockHeld => m_lock.IsReaderLockHeld;

	internal bool IsWriterLockHeld => m_lock.IsWriterLockHeld;

	internal AutoReaderWriterLock(EcsReaderWriterLock theLock)
		: this(theLock, LockState.Released, 0)
	{
	}

	internal AutoReaderWriterLock(EcsReaderWriterLock theLock, LockState state)
		: this(theLock, state, 540000)
	{
	}

	internal AutoReaderWriterLock(EcsReaderWriterLock theLock, LockState state, int timeout)
	{
		ExceptionHelper.VerifyArgumentNonNull(theLock, "theLock");
		m_lock = theLock;
		switch (state)
		{
		case LockState.Reader:
			AcquireReaderLock(timeout);
			break;
		case LockState.Writer:
			AcquireWriterLock(timeout);
			break;
		}
	}

	void IDisposable.Dispose()
	{
		GC.SuppressFinalize(this);
		if (!m_disposed)
		{
			switch (m_lockState)
			{
			case LockState.Reader:
				ReleaseReaderLock();
				break;
			case LockState.Writer:
				ReleaseWriterLock();
				break;
			}
		}
		m_disposed = true;
	}

	internal void AcquireReaderLock(int milliseconds)
	{
		if (!VerifyReleasedLockState(out var exception))
		{
			throw exception;
		}
		m_lock.AcquireReaderLock(milliseconds);
		m_lockState = LockState.Reader;
	}

	internal void ReleaseReaderLock()
	{
		if (!VerifyReaderLockState(out var exception))
		{
			throw exception;
		}
		m_lock.ReleaseReaderLock();
		m_lockState = LockState.Released;
	}

	internal void AcquireWriterLock(int milliseconds)
	{
		if (!VerifyReleasedLockState(out var exception))
		{
			throw exception;
		}
		m_lock.AcquireWriterLock(milliseconds);
		m_lockState = LockState.Writer;
	}

	internal void ReleaseWriterLock()
	{
		if (!VerifyWriterLockState(out var exception))
		{
			throw exception;
		}
		m_lock.ReleaseWriterLock();
		m_lockState = LockState.Released;
	}

	internal void UpgradeToWriterLock(int milliseconds)
	{
		if (!VerifyReaderLockState(out var exception))
		{
			throw exception;
		}
		m_lockCookie = m_lock.UpgradeToWriterLock(milliseconds);
		m_lockState = LockState.Writer;
	}

	internal void DowngradeFromWriterLock()
	{
		if (!VerifyWriterLockState(out var exception))
		{
			throw exception;
		}
		m_lock.DowngradeFromWriterLock(ref m_lockCookie);
		m_lockState = LockState.Reader;
	}

	internal void ReleaseReaderOrWriterLock()
	{
		if (VerifyReleasedLockState(out var exception))
		{
			throw exception;
		}
		if (IsReaderLockHeld)
		{
			ReleaseReaderLock();
		}
		else
		{
			ReleaseWriterLock();
		}
	}

	private bool VerifyReleasedLockState(out Exception exception)
	{
		exception = null;
		if (m_lockState != LockState.Released)
		{
			exception = new InvalidOperationException("The lock is not released.");
		}
		return exception == null;
	}

	private bool VerifyReaderLockState(out Exception exception)
	{
		exception = null;
		if (m_lockState != LockState.Reader)
		{
			exception = new InvalidOperationException("The lock is not locked for reading.");
		}
		return exception == null;
	}

	private bool VerifyWriterLockState(out Exception exception)
	{
		exception = null;
		if (m_lockState != LockState.Writer)
		{
			exception = new InvalidOperationException("The lock is not locked for writing.");
		}
		return exception == null;
	}
}
