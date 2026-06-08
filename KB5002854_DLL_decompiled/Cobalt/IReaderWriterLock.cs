using System;

namespace Cobalt;

public interface IReaderWriterLock : IDisposable
{
	bool IsReaderLockHeld { get; }

	bool IsWriterLockHeld { get; }

	IDisposable AcquireReaderLock();

	IDisposable AcquireUpgradableReaderLock();

	IDisposable AcquireWriterLock();
}
