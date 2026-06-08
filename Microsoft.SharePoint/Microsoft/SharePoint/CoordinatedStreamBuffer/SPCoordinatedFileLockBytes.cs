using System;
using System.ComponentModel;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A8D RID: 6797
	internal class SPCoordinatedFileLockBytes : SPCoordinatedLockBytesBase, ILockBytes, IClose
	{
		// Token: 0x06010FD1 RID: 69585 RVA: 0x00693BBD File Offset: 0x00691DBD
		internal SPCoordinatedFileLockBytes(SPCoordinatedFileStream cfs)
			: base(cfs)
		{
			this.m_cfs = cfs;
		}

		// Token: 0x06010FD2 RID: 69586 RVA: 0x00693BD0 File Offset: 0x00691DD0
		internal unsafe override void ReadAtInternal(long offset, byte* data, uint cb, out uint cbRead)
		{
			long num = 0L;
			cbRead = 0U;
			SafeFileHandle safeFileHandle = this.m_cfs.SafeFileHandle;
			if (SPKernel32.SetFilePointerEx(safeFileHandle, offset, out num, 0) == 0)
			{
				throw new Win32Exception();
			}
			while (cb > 0U)
			{
				uint num2 = 0U;
				SPKernel32.ReadFile(safeFileHandle, data, cb, out num2);
				data += num2;
				cb -= num2;
				cbRead += num2;
			}
		}

		// Token: 0x06010FD3 RID: 69587 RVA: 0x00693C24 File Offset: 0x00691E24
		internal unsafe override void WriteAtInternal(long offset, byte* data, uint cb, out uint cbWritten)
		{
			long num = 0L;
			cbWritten = 0U;
			SafeFileHandle safeFileHandle = this.m_cfs.SafeFileHandle;
			if (SPKernel32.SetFilePointerEx(safeFileHandle, offset, out num, 0) == 0)
			{
				throw new Win32Exception();
			}
			while (cb > 0U)
			{
				uint num2 = 0U;
				SPKernel32.WriteFile(safeFileHandle, data, cb, out num2);
				data += num2;
				cb -= num2;
				cbWritten += num2;
			}
		}

		// Token: 0x0400AE4B RID: 44619
		private SPCoordinatedFileStream m_cfs;
	}
}
