using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A8B RID: 6795
	internal abstract class SPCoordinatedLockBytesBase : ILockBytes, IClose
	{
		// Token: 0x170053AD RID: 21421
		// (get) Token: 0x06010FB7 RID: 69559 RVA: 0x006938DC File Offset: 0x00691ADC
		internal ISPCoordinatedLockBytesSource LockBytesSource
		{
			get
			{
				return this.m_clbs;
			}
		}

		// Token: 0x06010FB8 RID: 69560 RVA: 0x006938E4 File Offset: 0x00691AE4
		internal SPCoordinatedLockBytesBase(ISPCoordinatedLockBytesSource clbs)
		{
			this.m_clbs = clbs;
		}

		// Token: 0x06010FB9 RID: 69561 RVA: 0x006938F4 File Offset: 0x00691AF4
		[PreserveSig]
		public unsafe virtual int ReadAt(long offset, byte* data, uint cb, out uint cbRead)
		{
			uint num = cb;
			long length = this.m_clbs.Length;
			if (offset > length)
			{
				num = 0U;
				offset = 0L;
			}
			else if (offset + (long)((ulong)cb) > length)
			{
				num = (uint)(length - offset);
			}
			SPInterval spinterval = SPInterval.FromOffsetCount(offset, (long)((ulong)num));
			this.m_clbs.EnsureOkToRead(spinterval);
			this.ReadAtInternal(offset, data, num, out cbRead);
			return 0;
		}

		// Token: 0x06010FBA RID: 69562 RVA: 0x00693948 File Offset: 0x00691B48
		[PreserveSig]
		public unsafe virtual int WriteAt(long offset, byte* data, uint cb, out uint cbWritten)
		{
			this.m_clbs.EnsureOkToWrite();
			if (cb > 0U)
			{
				this.WriteAtInternal(offset, data, cb, out cbWritten);
			}
			else
			{
				cbWritten = 0U;
			}
			if (cbWritten >= cb)
			{
				return 0;
			}
			return -2147287011;
		}

		// Token: 0x06010FBB RID: 69563 RVA: 0x00693977 File Offset: 0x00691B77
		public virtual void Flush()
		{
			this.m_clbs.Flush();
		}

		// Token: 0x06010FBC RID: 69564 RVA: 0x00693984 File Offset: 0x00691B84
		public virtual void SetSize(long cb)
		{
			this.m_clbs.SetLength(cb);
		}

		// Token: 0x06010FBD RID: 69565 RVA: 0x00693992 File Offset: 0x00691B92
		[PreserveSig]
		public virtual int LockRegion(long offset, ulong length, LOCKTYPE type)
		{
			return -2147287039;
		}

		// Token: 0x06010FBE RID: 69566 RVA: 0x00693999 File Offset: 0x00691B99
		[PreserveSig]
		public virtual int UnlockRegion(long offset, ulong length, LOCKTYPE type)
		{
			return -2147287039;
		}

		// Token: 0x06010FBF RID: 69567 RVA: 0x006939A0 File Offset: 0x00691BA0
		public virtual void Stat(out global::System.Runtime.InteropServices.ComTypes.STATSTG statStorage, STATFLAG flags)
		{
			statStorage = default(global::System.Runtime.InteropServices.ComTypes.STATSTG);
			statStorage.pwcsName = null;
			statStorage.type = 3;
			statStorage.cbSize = this.m_clbs.Length;
			statStorage.mtime.dwLowDateTime = 0;
			statStorage.mtime.dwHighDateTime = 0;
			statStorage.ctime = statStorage.mtime;
			statStorage.atime = statStorage.mtime;
			statStorage.grfMode = 67108930;
			statStorage.grfLocksSupported = 0;
			statStorage.clsid = Guid.Empty;
			statStorage.grfStateBits = 0;
			statStorage.reserved = 0;
		}

		// Token: 0x06010FC0 RID: 69568 RVA: 0x00693A2E File Offset: 0x00691C2E
		public virtual void Close()
		{
			if (this.m_clbs != null)
			{
				this.m_clbs.Dispose();
				this.m_clbs = null;
			}
		}

		// Token: 0x06010FC1 RID: 69569 RVA: 0x00693A4A File Offset: 0x00691C4A
		public Stream GetStream()
		{
			return this.m_clbs.GetStream();
		}

		// Token: 0x06010FC2 RID: 69570
		internal unsafe abstract void ReadAtInternal(long offset, byte* data, uint cb, out uint cbRead);

		// Token: 0x06010FC3 RID: 69571
		internal unsafe abstract void WriteAtInternal(long offset, byte* data, uint cb, out uint cbWritten);

		// Token: 0x0400AE3F RID: 44607
		private const int STG_E_READFAULT = -2147287010;

		// Token: 0x0400AE40 RID: 44608
		private const int STG_E_WRITEFAULT = -2147287011;

		// Token: 0x0400AE41 RID: 44609
		private const int STG_E_INVALIDFUNCTION = -2147287039;

		// Token: 0x0400AE42 RID: 44610
		private const int S_OK = 0;

		// Token: 0x0400AE43 RID: 44611
		private const int STGM_DELETEONRELEASE = 67108864;

		// Token: 0x0400AE44 RID: 44612
		private const int STGM_SHARE_DENY_NONE = 64;

		// Token: 0x0400AE45 RID: 44613
		private const int STGM_READWRITE = 2;

		// Token: 0x0400AE46 RID: 44614
		private const int STGY_LOCKBYTES = 3;

		// Token: 0x0400AE47 RID: 44615
		private ISPCoordinatedLockBytesSource m_clbs;
	}
}
