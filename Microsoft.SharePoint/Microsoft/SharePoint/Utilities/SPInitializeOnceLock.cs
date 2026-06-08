using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200205F RID: 8287
	internal static class SPInitializeOnceLock
	{
		// Token: 0x170061BC RID: 25020
		// (get) Token: 0x0601460F RID: 83471 RVA: 0x007E2551 File Offset: 0x007E0751
		internal static ISPReaderWriterLock Lock
		{
			get
			{
				return SPInitializeOnceLock.s_Lock;
			}
		}

		// Token: 0x06014610 RID: 83472 RVA: 0x007E2558 File Offset: 0x007E0758
		public static IDisposable AcquireReaderLock()
		{
			return SPInitializeOnceLock.s_Lock.AcquireReaderLock();
		}

		// Token: 0x06014611 RID: 83473 RVA: 0x007E2564 File Offset: 0x007E0764
		public static IDisposable AcquireWriterLock()
		{
			return SPInitializeOnceLock.s_Lock.AcquireWriterLock();
		}

		// Token: 0x0400D542 RID: 54594
		private static ISPReaderWriterLock s_Lock = SPReaderWriterLock.Create("SPInitializeOnceLock");
	}
}
