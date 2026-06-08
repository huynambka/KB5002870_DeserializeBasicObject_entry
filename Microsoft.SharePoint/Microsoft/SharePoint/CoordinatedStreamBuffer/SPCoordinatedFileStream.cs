using System;
using System.IO;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A8C RID: 6796
	internal class SPCoordinatedFileStream : FileStream, ISPCoordinatedLockBytesSource, IDisposable
	{
		// Token: 0x06010FC4 RID: 69572 RVA: 0x00693A57 File Offset: 0x00691C57
		public SPCoordinatedFileStream(SafeFileHandle handle, SPCoordinatedStreamBuffer csm)
			: base(handle, FileAccess.ReadWrite, 1, false)
		{
			this.m_csb = csm;
			this.m_csb.OnIntervalFilled += this.OnFilledInterval;
		}

		// Token: 0x06010FC5 RID: 69573 RVA: 0x00693A84 File Offset: 0x00691C84
		public override int Read(byte[] array, int offset, int count)
		{
			SPInterval spinterval = SPInterval.FromOffsetCount(this.Position, (long)count);
			this.EnsureOkToRead(spinterval);
			return base.Read(array, offset, count);
		}

		// Token: 0x06010FC6 RID: 69574 RVA: 0x00693AB0 File Offset: 0x00691CB0
		public override int ReadByte()
		{
			SPInterval spinterval = SPInterval.FromOffsetCount(this.Position, 1L);
			this.EnsureOkToRead(spinterval);
			return base.ReadByte();
		}

		// Token: 0x06010FC7 RID: 69575 RVA: 0x00693AD8 File Offset: 0x00691CD8
		public override void SetLength(long length)
		{
			this.EnsureOkToWrite();
			base.SetLength(length);
		}

		// Token: 0x06010FC8 RID: 69576 RVA: 0x00693AE7 File Offset: 0x00691CE7
		public override void Write(byte[] array, int offset, int count)
		{
			this.EnsureOkToWrite();
			base.Write(array, offset, count);
		}

		// Token: 0x06010FC9 RID: 69577 RVA: 0x00693AF8 File Offset: 0x00691CF8
		public override void WriteByte(byte b)
		{
			this.EnsureOkToWrite();
			base.WriteByte(b);
		}

		// Token: 0x06010FCA RID: 69578 RVA: 0x00693B07 File Offset: 0x00691D07
		private void OnFilledInterval(SPInterval i)
		{
			this.m_fNeedFlush = true;
		}

		// Token: 0x06010FCB RID: 69579 RVA: 0x00693B10 File Offset: 0x00691D10
		public void EnsureOkToWrite()
		{
			this.m_csb.ResetUnneeded();
			this.m_csb.WaitForFullFile();
		}

		// Token: 0x06010FCC RID: 69580 RVA: 0x00693B28 File Offset: 0x00691D28
		public void EnsureOkToRead(SPInterval i)
		{
			this.m_csb.WaitForIntervalFill(i);
			if (this.m_fNeedFlush)
			{
				this.m_fNeedFlush = false;
				this.Flush();
			}
		}

		// Token: 0x06010FCD RID: 69581 RVA: 0x00693B4B File Offset: 0x00691D4B
		public ILockBytes GetLockBytes()
		{
			if (this.m_cflb == null)
			{
				this.m_cflb = new SPCoordinatedFileLockBytes(this);
			}
			return this.m_cflb;
		}

		// Token: 0x06010FCE RID: 69582 RVA: 0x00693B68 File Offset: 0x00691D68
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.m_csb != null)
				{
					this.m_csb.Shutdown();
					this.m_csb = null;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06010FCF RID: 69583 RVA: 0x00693BAC File Offset: 0x00691DAC
		public virtual Stream GetStream()
		{
			return this;
		}

		// Token: 0x06010FD0 RID: 69584 RVA: 0x00693BAF File Offset: 0x00691DAF
		public virtual void RestrictFillInterval(SPInterval i)
		{
			this.m_csb.RestrictFillInterval(i);
		}

		// Token: 0x0400AE48 RID: 44616
		private SPCoordinatedStreamBuffer m_csb;

		// Token: 0x0400AE49 RID: 44617
		private bool m_fNeedFlush;

		// Token: 0x0400AE4A RID: 44618
		private SPCoordinatedFileLockBytes m_cflb;
	}
}
