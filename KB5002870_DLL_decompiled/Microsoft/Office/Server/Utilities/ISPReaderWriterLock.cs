using System;

namespace Microsoft.Office.Server.Utilities;

internal interface ISPReaderWriterLock : IDisposable
{
	bool IsReaderLockHeld { get; }

	bool IsWriterLockHeld { get; }

	IDisposable AcquireReaderLock();

	IDisposable AcquireUpgradableReaderLock();

	IDisposable AcquireWriterLock();
}
