using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A97 RID: 6807
	internal class SPCoordinatedStreamBufferOnNativeMemory : SPCoordinatedStreamBuffer
	{
		// Token: 0x0601104D RID: 69709 RVA: 0x00695532 File Offset: 0x00693732
		internal unsafe SPCoordinatedStreamBufferOnNativeMemory(byte* data, int cb)
			: base((long)cb)
		{
			this.m_cnbs = new SPCoordinatedNativeBufferStream((IntPtr)((void*)data), cb);
		}

		// Token: 0x0601104E RID: 69710 RVA: 0x0069554E File Offset: 0x0069374E
		public override void SetLength(long length)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0601104F RID: 69711 RVA: 0x00695555 File Offset: 0x00693755
		[PreserveSig]
		public unsafe override int FillAtOffsetFromIntPtr(long offset, byte* data, uint length)
		{
			return -2147024809;
		}

		// Token: 0x06011050 RID: 69712 RVA: 0x0069555C File Offset: 0x0069375C
		public override void FillAtOffsetFromByteArray(long offset, byte[] rgb, int length, int rgbOffset)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06011051 RID: 69713 RVA: 0x00695563 File Offset: 0x00693763
		public override void FillFromChunkedByteArray(SPChunkedArray<byte> chunkedarr)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06011052 RID: 69714 RVA: 0x0069556A File Offset: 0x0069376A
		public override Stream GetStream()
		{
			return this.m_cnbs;
		}

		// Token: 0x06011053 RID: 69715 RVA: 0x00695572 File Offset: 0x00693772
		public override ILockBytes GetLockBytes()
		{
			return this.m_cnbs.GetLockBytes();
		}

		// Token: 0x0400AE68 RID: 44648
		private const int E_INVALIDARG = -2147024809;

		// Token: 0x0400AE69 RID: 44649
		private SPCoordinatedNativeBufferStream m_cnbs;
	}
}
