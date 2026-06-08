using System.Threading;

namespace Microsoft.Office.Access.Services;

internal class EcsReaderWriterLock : LockInfo
{
	private ReaderWriterLock m_readerWriterLock = new ReaderWriterLock();

	internal bool IsReaderLockHeld => m_readerWriterLock.IsReaderLockHeld;

	internal bool IsWriterLockHeld => m_readerWriterLock.IsWriterLockHeld;

	internal EcsReaderWriterLock()
	{
	}

	internal void AcquireReaderLock(int ms)
	{
		m_readerWriterLock.AcquireReaderLock(ms);
	}

	internal void ReleaseReaderLock()
	{
		m_readerWriterLock.ReleaseReaderLock();
	}

	internal void ReleaseWriterLock()
	{
		m_readerWriterLock.ReleaseWriterLock();
	}

	internal LockCookie UpgradeToWriterLock(int ms)
	{
		return m_readerWriterLock.UpgradeToWriterLock(ms);
	}

	internal void AcquireWriterLock(int ms)
	{
		m_readerWriterLock.AcquireWriterLock(ms);
	}

	internal void DowngradeFromWriterLock(ref LockCookie cookie)
	{
		m_readerWriterLock.DowngradeFromWriterLock(ref cookie);
	}

	internal LockCookie ReleaseLock()
	{
		return m_readerWriterLock.ReleaseLock();
	}
}
