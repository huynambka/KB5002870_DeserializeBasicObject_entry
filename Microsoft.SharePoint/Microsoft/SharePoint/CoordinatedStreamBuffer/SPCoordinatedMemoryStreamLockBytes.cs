using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A90 RID: 6800
	internal class SPCoordinatedMemoryStreamLockBytes : SPCoordinatedLockBytesBase, ILockBytes, IClose
	{
		// Token: 0x06010FFE RID: 69630 RVA: 0x0069449D File Offset: 0x0069269D
		internal SPCoordinatedMemoryStreamLockBytes(SPCoordinatedMemoryStream cms)
			: base(cms)
		{
			this.m_ms = cms;
		}

		// Token: 0x06010FFF RID: 69631 RVA: 0x006944AD File Offset: 0x006926AD
		internal unsafe override void ReadAtInternal(long offset, byte* data, uint cb, out uint cbRead)
		{
			cbRead = this.m_ms.ReadAt(offset, data, cb);
		}

		// Token: 0x06011000 RID: 69632 RVA: 0x006944C0 File Offset: 0x006926C0
		internal unsafe override void WriteAtInternal(long offset, byte* data, uint cb, out uint cbWritten)
		{
			cbWritten = this.m_ms.WriteAt(offset, data, cb);
		}

		// Token: 0x0400AE52 RID: 44626
		private SPChunkedStream m_ms;
	}
}
