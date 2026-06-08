using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A92 RID: 6802
	internal class SPCoordinatedNativeBufferLockBytes : SPCoordinatedLockBytesBase, ILockBytes, IClose
	{
		// Token: 0x06011018 RID: 69656 RVA: 0x00694827 File Offset: 0x00692A27
		internal SPCoordinatedNativeBufferLockBytes(SPCoordinatedNativeBufferStream cnbs)
			: base(cnbs)
		{
			this.m_cnbs = cnbs;
		}

		// Token: 0x06011019 RID: 69657 RVA: 0x00694838 File Offset: 0x00692A38
		internal unsafe override void ReadAtInternal(long offset, byte* data, uint cb, out uint cbRead)
		{
			int num = (int)((cb > 2147483647U) ? 2147483647U : cb);
			if (offset > this.m_cnbs.Length || offset > 2147483647L)
			{
				cbRead = 0U;
				return;
			}
			if (offset + (long)num > this.m_cnbs.Length)
			{
				num = (int)(this.m_cnbs.Length - offset);
			}
			MemoryStream memoryStream = this.m_cnbs.MemoryStream;
			if (memoryStream == null)
			{
				byte* bytes = this.m_cnbs.Bytes;
				SPChunkedStringBuffer.Vmemcpy(data, bytes + offset, num);
			}
			else
			{
				byte[] buffer = memoryStream.GetBuffer();
				Marshal.Copy(buffer, (int)offset, (IntPtr)((void*)data), num);
			}
			cbRead = (uint)num;
		}

		// Token: 0x0601101A RID: 69658 RVA: 0x006948D4 File Offset: 0x00692AD4
		internal unsafe override void WriteAtInternal(long offset, byte* data, uint cb, out uint cbWritten)
		{
			if (offset > 2147483647L)
			{
				throw SPUtility.GetStandardArgumentException("offset");
			}
			if (offset + (long)((ulong)cb) > 2147483647L)
			{
				throw SPUtility.GetStandardArgumentException("cb");
			}
			MemoryStream memoryStream = this.m_cnbs.EnsureMemoryStream();
			if (offset + (long)((ulong)cb) > memoryStream.Length)
			{
				this.SetSize(offset + (long)((ulong)cb));
			}
			byte[] buffer = memoryStream.GetBuffer();
			Marshal.Copy((IntPtr)((void*)data), buffer, (int)offset, (int)cb);
			cbWritten = cb;
		}

		// Token: 0x0400AE58 RID: 44632
		private SPCoordinatedNativeBufferStream m_cnbs;
	}
}
