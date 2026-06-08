using System;

namespace Microsoft.SharePoint.Utilities;

internal static class SPInitializeOnceLock
{
	private static ISPReaderWriterLock s_Lock = SPReaderWriterLock.Create("SPInitializeOnceLock");

	internal static ISPReaderWriterLock Lock => s_Lock;

	public static IDisposable AcquireReaderLock()
	{
		return s_Lock.AcquireReaderLock();
	}

	public static IDisposable AcquireWriterLock()
	{
		return s_Lock.AcquireWriterLock();
	}
}
