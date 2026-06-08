using System;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A8A RID: 6794
	internal interface ISPCoordinatedLockBytesSource : IDisposable
	{
		// Token: 0x06010FAF RID: 69551
		void EnsureOkToRead(SPInterval i);

		// Token: 0x06010FB0 RID: 69552
		void EnsureOkToWrite();

		// Token: 0x06010FB1 RID: 69553
		void Flush();

		// Token: 0x06010FB2 RID: 69554
		void SetLength(long cb);

		// Token: 0x170053AC RID: 21420
		// (get) Token: 0x06010FB3 RID: 69555
		long Length { get; }

		// Token: 0x06010FB4 RID: 69556
		ILockBytes GetLockBytes();

		// Token: 0x06010FB5 RID: 69557
		Stream GetStream();

		// Token: 0x06010FB6 RID: 69558
		void RestrictFillInterval(SPInterval i);
	}
}
