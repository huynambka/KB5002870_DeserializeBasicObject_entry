using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200216E RID: 8558
	internal class SPWrapperStream : Stream
	{
		// Token: 0x06014F23 RID: 85795 RVA: 0x008156EA File Offset: 0x008138EA
		internal SPWrapperStream(Stream stream)
			: this(stream, true)
		{
		}

		// Token: 0x06014F24 RID: 85796 RVA: 0x008156F4 File Offset: 0x008138F4
		internal SPWrapperStream(Stream stream, bool ownStream)
		{
			this.m_stream = stream;
			this.m_ownStream = ownStream;
		}

		// Token: 0x17006455 RID: 25685
		// (get) Token: 0x06014F25 RID: 85797 RVA: 0x0081570A File Offset: 0x0081390A
		public override bool CanRead
		{
			get
			{
				return this.m_stream.CanRead;
			}
		}

		// Token: 0x17006456 RID: 25686
		// (get) Token: 0x06014F26 RID: 85798 RVA: 0x00815717 File Offset: 0x00813917
		public override bool CanSeek
		{
			get
			{
				return this.m_stream.CanSeek;
			}
		}

		// Token: 0x17006457 RID: 25687
		// (get) Token: 0x06014F27 RID: 85799 RVA: 0x00815724 File Offset: 0x00813924
		public override bool CanTimeout
		{
			get
			{
				return this.m_stream.CanTimeout;
			}
		}

		// Token: 0x17006458 RID: 25688
		// (get) Token: 0x06014F28 RID: 85800 RVA: 0x00815731 File Offset: 0x00813931
		public override bool CanWrite
		{
			get
			{
				return this.m_stream.CanWrite;
			}
		}

		// Token: 0x17006459 RID: 25689
		// (get) Token: 0x06014F29 RID: 85801 RVA: 0x0081573E File Offset: 0x0081393E
		public override long Length
		{
			get
			{
				return this.m_stream.Length;
			}
		}

		// Token: 0x1700645A RID: 25690
		// (get) Token: 0x06014F2A RID: 85802 RVA: 0x0081574B File Offset: 0x0081394B
		// (set) Token: 0x06014F2B RID: 85803 RVA: 0x00815758 File Offset: 0x00813958
		public override long Position
		{
			get
			{
				return this.m_stream.Position;
			}
			set
			{
				this.m_stream.Position = value;
			}
		}

		// Token: 0x1700645B RID: 25691
		// (get) Token: 0x06014F2C RID: 85804 RVA: 0x00815766 File Offset: 0x00813966
		// (set) Token: 0x06014F2D RID: 85805 RVA: 0x00815773 File Offset: 0x00813973
		public override int ReadTimeout
		{
			get
			{
				return this.m_stream.ReadTimeout;
			}
			set
			{
				this.m_stream.ReadTimeout = value;
			}
		}

		// Token: 0x1700645C RID: 25692
		// (get) Token: 0x06014F2E RID: 85806 RVA: 0x00815781 File Offset: 0x00813981
		// (set) Token: 0x06014F2F RID: 85807 RVA: 0x0081578E File Offset: 0x0081398E
		public override int WriteTimeout
		{
			get
			{
				return this.m_stream.WriteTimeout;
			}
			set
			{
				this.m_stream.WriteTimeout = value;
			}
		}

		// Token: 0x06014F30 RID: 85808 RVA: 0x0081579C File Offset: 0x0081399C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.m_ownStream)
			{
				this.m_stream.Dispose();
			}
		}

		// Token: 0x06014F31 RID: 85809 RVA: 0x008157B4 File Offset: 0x008139B4
		public override void Flush()
		{
			this.m_stream.Flush();
		}

		// Token: 0x06014F32 RID: 85810 RVA: 0x008157C1 File Offset: 0x008139C1
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.m_stream.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x06014F33 RID: 85811 RVA: 0x008157D5 File Offset: 0x008139D5
		public override int EndRead(IAsyncResult asyncResult)
		{
			return this.m_stream.EndRead(asyncResult);
		}

		// Token: 0x06014F34 RID: 85812 RVA: 0x008157E3 File Offset: 0x008139E3
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.m_stream.BeginWrite(buffer, offset, count, callback, state);
		}

		// Token: 0x06014F35 RID: 85813 RVA: 0x008157F7 File Offset: 0x008139F7
		public override void EndWrite(IAsyncResult asyncResult)
		{
			this.m_stream.EndWrite(asyncResult);
		}

		// Token: 0x06014F36 RID: 85814 RVA: 0x00815805 File Offset: 0x00813A05
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.m_stream.Seek(offset, origin);
		}

		// Token: 0x06014F37 RID: 85815 RVA: 0x00815814 File Offset: 0x00813A14
		public override void SetLength(long length)
		{
			this.m_stream.SetLength(length);
		}

		// Token: 0x06014F38 RID: 85816 RVA: 0x00815822 File Offset: 0x00813A22
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this.m_stream.Read(buffer, offset, count);
		}

		// Token: 0x06014F39 RID: 85817 RVA: 0x00815832 File Offset: 0x00813A32
		public override int ReadByte()
		{
			return this.m_stream.ReadByte();
		}

		// Token: 0x06014F3A RID: 85818 RVA: 0x0081583F File Offset: 0x00813A3F
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.m_stream.Write(buffer, offset, count);
		}

		// Token: 0x06014F3B RID: 85819 RVA: 0x0081584F File Offset: 0x00813A4F
		public override void WriteByte(byte byteToWrite)
		{
			this.m_stream.WriteByte(byteToWrite);
		}

		// Token: 0x06014F3C RID: 85820 RVA: 0x0081585D File Offset: 0x00813A5D
		public override string ToString()
		{
			return this.m_stream.ToString();
		}

		// Token: 0x06014F3D RID: 85821 RVA: 0x0081586A File Offset: 0x00813A6A
		public override bool Equals(object obj)
		{
			return this.m_stream.Equals(obj);
		}

		// Token: 0x06014F3E RID: 85822 RVA: 0x00815878 File Offset: 0x00813A78
		public override int GetHashCode()
		{
			return this.m_stream.GetHashCode();
		}

		// Token: 0x0400DA43 RID: 55875
		private Stream m_stream;

		// Token: 0x0400DA44 RID: 55876
		private bool m_ownStream;
	}
}
