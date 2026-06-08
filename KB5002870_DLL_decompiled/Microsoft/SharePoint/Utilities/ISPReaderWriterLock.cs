using System;

namespace Microsoft.SharePoint.Utilities;

internal interface ISPReaderWriterLock : IDisposable
{
	bool IsReaderLockHeld { get; }

	bool IsWriterLockHeld { get; }

	IDisposable AcquireReaderLock();

	IDisposable AcquireUpgradableReaderLock();

	IDisposable AcquireWriterLock();
}
