using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A95 RID: 6805
	internal class SPCoordinatedStreamBufferOnFile : SPCoordinatedStreamBuffer, IClose
	{
		// Token: 0x0601103A RID: 69690 RVA: 0x00694FC8 File Offset: 0x006931C8
		internal SPCoordinatedStreamBufferOnFile(long offsetMax)
			: base(offsetMax)
		{
			SafeFileHandle safeFileHandle = null;
			using (SPRequest requestNoAuth = SPFarm.RequestNoAuth)
			{
				IntPtr intPtr = requestNoAuth.CreateTemporaryFile(1073741824U);
				safeFileHandle = new SafeFileHandle(intPtr, true);
			}
			this.m_stm = new FileStream(safeFileHandle, FileAccess.Write, 1, false);
			object obj = SPThreadContext.Get("TotalCoordinatedStreamBufferDiskAllocs");
			long num;
			if (obj == null)
			{
				num = 1L;
			}
			else
			{
				num = (long)obj + 1L;
			}
			SPThreadContext.Set("TotalCoordinatedStreamBufferDiskAllocs", num);
		}

		// Token: 0x0601103B RID: 69691 RVA: 0x00695054 File Offset: 0x00693254
		public override void SetLength(long length)
		{
			this.m_stm.SetLength(length);
		}

		// Token: 0x0601103C RID: 69692 RVA: 0x00695064 File Offset: 0x00693264
		[PreserveSig]
		public unsafe override int FillAtOffsetFromIntPtr(long offset, byte* data, uint length)
		{
			long num = 0L;
			uint num2 = length;
			SafeFileHandle safeFileHandle = this.m_stm.SafeFileHandle;
			if (SPKernel32.SetFilePointerEx(safeFileHandle, offset, out num, 0) == 0)
			{
				return Marshal.GetHRForLastWin32Error();
			}
			while (num2 > 0U)
			{
				uint num3 = 0U;
				if (SPKernel32.WriteFile(safeFileHandle, data, num2, out num3) == 0)
				{
					return Marshal.GetHRForLastWin32Error();
				}
				data += num3;
				num2 -= num3;
			}
			base.MarkFilled(SPInterval.FromOffsetCount(offset, (long)((ulong)length)));
			return 0;
		}

		// Token: 0x0601103D RID: 69693 RVA: 0x006950C4 File Offset: 0x006932C4
		public override void FillAtOffsetFromByteArray(long offset, byte[] rgb, int length, int rgbOffset)
		{
			this.m_stm.Position = offset;
			this.m_stm.Write(rgb, rgbOffset, length);
			base.MarkFilled(SPInterval.FromOffsetCount(offset, (long)length));
		}

		// Token: 0x0601103E RID: 69694 RVA: 0x006950F0 File Offset: 0x006932F0
		public override void FillFromChunkedByteArray(SPChunkedArray<byte> chunkedarr)
		{
			long num = 0L;
			foreach (SPArrayChunk<byte> sparrayChunk in chunkedarr.Chunks)
			{
				this.FillAtOffsetFromByteArray(num, sparrayChunk.ArrayChunk, sparrayChunk.Length, 0);
				num += (long)sparrayChunk.Length;
			}
		}

		// Token: 0x0601103F RID: 69695 RVA: 0x00695158 File Offset: 0x00693358
		public override Stream GetStream()
		{
			this.EnsureStream();
			return this.m_cfs;
		}

		// Token: 0x06011040 RID: 69696 RVA: 0x00695166 File Offset: 0x00693366
		public override ILockBytes GetLockBytes()
		{
			this.EnsureStream();
			return this.m_cfs.GetLockBytes();
		}

		// Token: 0x06011041 RID: 69697 RVA: 0x00695179 File Offset: 0x00693379
		public virtual void Close()
		{
			this.DoneFilling();
		}

		// Token: 0x06011042 RID: 69698 RVA: 0x00695181 File Offset: 0x00693381
		internal override void DoneFilling()
		{
			if (this.m_stm != null)
			{
				this.m_stm.Dispose();
				this.m_stm = null;
			}
		}

		// Token: 0x06011043 RID: 69699 RVA: 0x006951D8 File Offset: 0x006933D8
		private void EnsureStream()
		{
			if (this.m_cfs == null)
			{
				SafeFileHandle sfhOld = this.m_stm.SafeFileHandle;
				SafeFileHandle sfhNew = null;
				int error = 0;
				SecurityContext.RunAsProcess(delegate
				{
					sfhNew = SPKernel32.ReOpenFile(sfhOld, (SPKernel32.FileAccessFlags)3221225472U, FileShare.Read | FileShare.Write | FileShare.Delete, FileOptions.None);
					if (sfhNew.IsInvalid)
					{
						error = Marshal.GetLastWin32Error();
					}
				});
				if (error != 0)
				{
					SPKernel32.GetFileType(sfhOld);
					throw new Win32Exception(error);
				}
				this.m_cfs = new SPCoordinatedFileStream(sfhNew, this);
			}
		}

		// Token: 0x0400AE60 RID: 44640
		private const int S_OK = 0;

		// Token: 0x0400AE61 RID: 44641
		internal const string s_DiskAllocs = "TotalCoordinatedStreamBufferDiskAllocs";

		// Token: 0x0400AE62 RID: 44642
		private FileStream m_stm;

		// Token: 0x0400AE63 RID: 44643
		private SPCoordinatedFileStream m_cfs;
	}
}
