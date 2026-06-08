using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001F9D RID: 8093
	internal interface ISPReaderWriterLock : IDisposable
	{
		// Token: 0x06013F56 RID: 81750
		IDisposable AcquireReaderLock();

		// Token: 0x06013F57 RID: 81751
		IDisposable AcquireUpgradableReaderLock();

		// Token: 0x06013F58 RID: 81752
		IDisposable AcquireWriterLock();

		// Token: 0x1700604E RID: 24654
		// (get) Token: 0x06013F59 RID: 81753
		bool IsReaderLockHeld { get; }

		// Token: 0x1700604F RID: 24655
		// (get) Token: 0x06013F5A RID: 81754
		bool IsWriterLockHeld { get; }
	}
}
