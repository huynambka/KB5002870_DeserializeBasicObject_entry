using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A91 RID: 6801
	internal class SPCoordinatedNativeBufferStream : Stream, ISPCoordinatedLockBytesSource, IDisposable
	{
		// Token: 0x06011001 RID: 69633 RVA: 0x006944D3 File Offset: 0x006926D3
		public SPCoordinatedNativeBufferStream(IntPtr intptr, int cb)
		{
			this.m_intptr = intptr;
			this.m_cb = cb;
		}

		// Token: 0x170053B6 RID: 21430
		// (get) Token: 0x06011002 RID: 69634 RVA: 0x006944E9 File Offset: 0x006926E9
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170053B7 RID: 21431
		// (get) Token: 0x06011003 RID: 69635 RVA: 0x006944EC File Offset: 0x006926EC
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170053B8 RID: 21432
		// (get) Token: 0x06011004 RID: 69636 RVA: 0x006944EF File Offset: 0x006926EF
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06011005 RID: 69637 RVA: 0x006944F4 File Offset: 0x006926F4
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.m_mstm != null)
				{
					this.m_mstm.Dispose();
					this.m_mstm = null;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06011006 RID: 69638 RVA: 0x00694538 File Offset: 0x00692738
		public override void Flush()
		{
			if (this.m_mstm != null)
			{
				this.m_mstm.Flush();
			}
		}

		// Token: 0x170053B9 RID: 21433
		// (get) Token: 0x06011007 RID: 69639 RVA: 0x0069454D File Offset: 0x0069274D
		public override long Length
		{
			get
			{
				if (this.m_mstm != null)
				{
					return this.m_mstm.Length;
				}
				return (long)this.m_cb;
			}
		}

		// Token: 0x170053BA RID: 21434
		// (get) Token: 0x06011008 RID: 69640 RVA: 0x0069456A File Offset: 0x0069276A
		// (set) Token: 0x06011009 RID: 69641 RVA: 0x00694587 File Offset: 0x00692787
		public override long Position
		{
			get
			{
				if (this.m_mstm != null)
				{
					return this.m_mstm.Position;
				}
				return (long)this.m_position;
			}
			set
			{
				if (this.m_mstm != null)
				{
					this.m_mstm.Position = value;
					return;
				}
				if (value < 0L)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value > 2147483647L)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.m_position = (int)value;
			}
		}

		// Token: 0x0601100A RID: 69642 RVA: 0x006945C0 File Offset: 0x006927C0
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this.m_mstm != null)
			{
				return this.m_mstm.Read(buffer, offset, count);
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			int num = this.m_cb - this.m_position;
			if (num > count)
			{
				num = count;
			}
			if (num <= 0)
			{
				return 0;
			}
			Marshal.Copy((IntPtr)((long)this.m_intptr + (long)this.m_position), buffer, offset, num);
			this.m_position += num;
			return num;
		}

		// Token: 0x0601100B RID: 69643 RVA: 0x0069465C File Offset: 0x0069285C
		public override int ReadByte()
		{
			if (this.m_mstm != null)
			{
				return this.m_mstm.ReadByte();
			}
			if (this.m_position >= this.m_cb)
			{
				return -1;
			}
			int num = (int)Marshal.ReadByte(this.m_intptr, this.m_position);
			this.m_position++;
			return num;
		}

		// Token: 0x0601100C RID: 69644 RVA: 0x006946B0 File Offset: 0x006928B0
		public override long Seek(long offset, SeekOrigin origin)
		{
			if (this.m_mstm != null)
			{
				return this.m_mstm.Seek(offset, origin);
			}
			long num = offset;
			switch (origin)
			{
			case SeekOrigin.Begin:
				break;
			case SeekOrigin.Current:
				num += (long)this.m_position;
				break;
			case SeekOrigin.End:
				num += (long)this.m_cb;
				break;
			default:
				throw new ArgumentException();
			}
			if (num < 0L)
			{
				throw new IOException();
			}
			if (num > 2147483647L)
			{
				throw new IOException();
			}
			this.m_position = (int)num;
			return (long)this.m_position;
		}

		// Token: 0x0601100D RID: 69645 RVA: 0x00694732 File Offset: 0x00692932
		public override void SetLength(long length)
		{
			if (length != this.Length)
			{
				this.EnsureMemoryStream();
				this.m_mstm.SetLength(length);
			}
		}

		// Token: 0x0601100E RID: 69646 RVA: 0x00694750 File Offset: 0x00692950
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (count > 0)
			{
				this.EnsureMemoryStream();
				this.m_mstm.Write(buffer, offset, count);
			}
		}

		// Token: 0x0601100F RID: 69647 RVA: 0x0069476B File Offset: 0x0069296B
		public override void WriteByte(byte b)
		{
			this.EnsureMemoryStream();
			this.m_mstm.WriteByte(b);
		}

		// Token: 0x06011010 RID: 69648 RVA: 0x00694780 File Offset: 0x00692980
		public void EnsureOkToRead(SPInterval i)
		{
		}

		// Token: 0x06011011 RID: 69649 RVA: 0x00694782 File Offset: 0x00692982
		public void EnsureOkToWrite()
		{
		}

		// Token: 0x06011012 RID: 69650 RVA: 0x00694784 File Offset: 0x00692984
		internal MemoryStream EnsureMemoryStream()
		{
			if (this.m_mstm == null)
			{
				this.m_mstm = new MemoryStream(this.m_cb);
				this.m_mstm.SetLength((long)this.m_cb);
				Marshal.Copy(this.m_intptr, this.m_mstm.GetBuffer(), 0, this.m_cb);
				this.m_mstm.Position = (long)this.m_position;
			}
			return this.m_mstm;
		}

		// Token: 0x170053BB RID: 21435
		// (get) Token: 0x06011013 RID: 69651 RVA: 0x006947F1 File Offset: 0x006929F1
		internal MemoryStream MemoryStream
		{
			get
			{
				return this.m_mstm;
			}
		}

		// Token: 0x170053BC RID: 21436
		// (get) Token: 0x06011014 RID: 69652 RVA: 0x006947F9 File Offset: 0x006929F9
		internal unsafe byte* Bytes
		{
			get
			{
				return (byte*)(void*)this.m_intptr;
			}
		}

		// Token: 0x06011015 RID: 69653 RVA: 0x00694806 File Offset: 0x00692A06
		public ILockBytes GetLockBytes()
		{
			if (this.m_cnblb == null)
			{
				this.m_cnblb = new SPCoordinatedNativeBufferLockBytes(this);
			}
			return this.m_cnblb;
		}

		// Token: 0x06011016 RID: 69654 RVA: 0x00694822 File Offset: 0x00692A22
		public virtual Stream GetStream()
		{
			return this;
		}

		// Token: 0x06011017 RID: 69655 RVA: 0x00694825 File Offset: 0x00692A25
		public virtual void RestrictFillInterval(SPInterval i)
		{
		}

		// Token: 0x0400AE53 RID: 44627
		private IntPtr m_intptr;

		// Token: 0x0400AE54 RID: 44628
		private int m_cb;

		// Token: 0x0400AE55 RID: 44629
		private MemoryStream m_mstm;

		// Token: 0x0400AE56 RID: 44630
		private int m_position;

		// Token: 0x0400AE57 RID: 44631
		private SPCoordinatedNativeBufferLockBytes m_cnblb;
	}
}
