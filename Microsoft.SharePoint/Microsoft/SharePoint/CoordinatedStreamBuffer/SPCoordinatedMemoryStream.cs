using System;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A8F RID: 6799
	internal class SPCoordinatedMemoryStream : SPChunkedStream, ISPCoordinatedLockBytesSource, IDisposable
	{
		// Token: 0x06010FF2 RID: 69618 RVA: 0x00694349 File Offset: 0x00692549
		public SPCoordinatedMemoryStream(SPChunkedArrayList<byte> buf, SPCoordinatedStreamBuffer csm)
			: base(buf)
		{
			this.m_csb = csm;
		}

		// Token: 0x06010FF3 RID: 69619 RVA: 0x0069435C File Offset: 0x0069255C
		internal unsafe override uint ReadAt(long offset, byte* data, uint cb)
		{
			SPInterval spinterval = SPInterval.FromOffsetCount(offset, (long)((ulong)cb));
			this.EnsureOkToRead(spinterval);
			return base.ReadAt(offset, data, cb);
		}

		// Token: 0x06010FF4 RID: 69620 RVA: 0x00694384 File Offset: 0x00692584
		public override int Read(byte[] array, int offset, int count)
		{
			SPInterval spinterval = SPInterval.FromOffsetCount(this.Position, (long)count);
			this.EnsureOkToRead(spinterval);
			return base.Read(array, offset, count);
		}

		// Token: 0x06010FF5 RID: 69621 RVA: 0x006943B0 File Offset: 0x006925B0
		public override int ReadByte()
		{
			SPInterval spinterval = SPInterval.FromOffsetCount(this.Position, 1L);
			this.EnsureOkToRead(spinterval);
			return base.ReadByte();
		}

		// Token: 0x06010FF6 RID: 69622 RVA: 0x006943D8 File Offset: 0x006925D8
		public override void Write(byte[] array, int offset, int count)
		{
			this.m_csb.ResetUnneeded();
			this.EnsureOkToWrite();
			base.Write(array, offset, count);
		}

		// Token: 0x06010FF7 RID: 69623 RVA: 0x006943F4 File Offset: 0x006925F4
		public override void WriteByte(byte b)
		{
			this.m_csb.ResetUnneeded();
			this.EnsureOkToWrite();
			base.WriteByte(b);
		}

		// Token: 0x06010FF8 RID: 69624 RVA: 0x0069440E File Offset: 0x0069260E
		public void EnsureOkToRead(SPInterval i)
		{
			this.m_csb.WaitForIntervalFill(i);
		}

		// Token: 0x06010FF9 RID: 69625 RVA: 0x0069441C File Offset: 0x0069261C
		public void EnsureOkToWrite()
		{
			this.m_csb.WaitForFullFile();
		}

		// Token: 0x06010FFA RID: 69626 RVA: 0x00694429 File Offset: 0x00692629
		public ILockBytes GetLockBytes()
		{
			if (this.m_cmslb == null)
			{
				this.m_cmslb = new SPCoordinatedMemoryStreamLockBytes(this);
			}
			return this.m_cmslb;
		}

		// Token: 0x06010FFB RID: 69627 RVA: 0x00694448 File Offset: 0x00692648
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

		// Token: 0x06010FFC RID: 69628 RVA: 0x0069448C File Offset: 0x0069268C
		public virtual Stream GetStream()
		{
			return this;
		}

		// Token: 0x06010FFD RID: 69629 RVA: 0x0069448F File Offset: 0x0069268F
		public virtual void RestrictFillInterval(SPInterval i)
		{
			this.m_csb.RestrictFillInterval(i);
		}

		// Token: 0x0400AE50 RID: 44624
		private SPCoordinatedStreamBuffer m_csb;

		// Token: 0x0400AE51 RID: 44625
		private SPCoordinatedMemoryStreamLockBytes m_cmslb;
	}
}
