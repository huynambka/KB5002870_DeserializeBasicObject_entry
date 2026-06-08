using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200216F RID: 8559
	internal class SPForwardOnlySubstream : SPWrapperStream
	{
		// Token: 0x06014F3F RID: 85823 RVA: 0x00815888 File Offset: 0x00813A88
		public static void AdvanceStreamNoSeek(Stream stream, long count)
		{
			byte[] array = new byte[65536];
			while (count > 0L)
			{
				int num = 65536;
				if ((long)num > count)
				{
					num = (int)count;
				}
				string text = string.Format(CultureInfo.InvariantCulture, "AdvanceStreamNoSeek.Reading {0} bytes from the stream.", new object[] { num });
				using (new SPMonitoredScope(text, 250U, new ISPScopedPerformanceMonitor[0]))
				{
					num = stream.Read(array, 0, num);
				}
				if (num == 0)
				{
					return;
				}
				count -= (long)num;
			}
		}

		// Token: 0x06014F40 RID: 85824 RVA: 0x0081591C File Offset: 0x00813B1C
		public SPForwardOnlySubstream(Stream stream, long length)
			: base(stream, false)
		{
			this.m_length = length;
			this.m_position = 0L;
		}

		// Token: 0x1700645D RID: 25693
		// (get) Token: 0x06014F41 RID: 85825 RVA: 0x00815935 File Offset: 0x00813B35
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700645E RID: 25694
		// (get) Token: 0x06014F42 RID: 85826 RVA: 0x00815938 File Offset: 0x00813B38
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700645F RID: 25695
		// (get) Token: 0x06014F43 RID: 85827 RVA: 0x0081593B File Offset: 0x00813B3B
		public override long Length
		{
			get
			{
				return this.m_length;
			}
		}

		// Token: 0x17006460 RID: 25696
		// (get) Token: 0x06014F44 RID: 85828 RVA: 0x00815943 File Offset: 0x00813B43
		// (set) Token: 0x06014F45 RID: 85829 RVA: 0x0081594B File Offset: 0x00813B4B
		public override long Position
		{
			get
			{
				return this.m_position;
			}
			set
			{
				if (value != this.m_position)
				{
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x06014F46 RID: 85830 RVA: 0x0081595C File Offset: 0x00813B5C
		public override void Flush()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06014F47 RID: 85831 RVA: 0x00815964 File Offset: 0x00813B64
		public override int EndRead(IAsyncResult asyncResult)
		{
			int num = base.EndRead(asyncResult);
			this.m_position += (long)num;
			return num;
		}

		// Token: 0x06014F48 RID: 85832 RVA: 0x00815989 File Offset: 0x00813B89
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06014F49 RID: 85833 RVA: 0x00815990 File Offset: 0x00813B90
		public override long Seek(long offset, SeekOrigin origin)
		{
			switch (origin)
			{
			case SeekOrigin.Begin:
				if (offset != this.m_position)
				{
					throw new InvalidOperationException();
				}
				break;
			case SeekOrigin.Current:
				if (offset != 0L)
				{
					throw new InvalidOperationException();
				}
				break;
			case SeekOrigin.End:
				if (offset + this.m_length != this.m_position)
				{
					throw new InvalidOperationException();
				}
				break;
			}
			return this.m_position;
		}

		// Token: 0x06014F4A RID: 85834 RVA: 0x008159E9 File Offset: 0x00813BE9
		public override void SetLength(long length)
		{
			if (this.m_length != length)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06014F4B RID: 85835 RVA: 0x008159FC File Offset: 0x00813BFC
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this.m_position + (long)count > this.m_length)
			{
				count = (int)(this.m_length - this.m_position);
			}
			string text = string.Format(CultureInfo.InvariantCulture, "Read : Reading {0} bytes from the stream.", new object[] { count });
			using (new SPMonitoredScope(text, 250U, new ISPScopedPerformanceMonitor[0]))
			{
				count = base.Read(buffer, offset, count);
			}
			this.m_position += (long)count;
			return count;
		}

		// Token: 0x06014F4C RID: 85836 RVA: 0x00815A94 File Offset: 0x00813C94
		public override int ReadByte()
		{
			if (this.m_position >= this.m_length)
			{
				return -1;
			}
			int num = base.ReadByte();
			if (num != -1)
			{
				this.m_position += 1L;
			}
			return num;
		}

		// Token: 0x06014F4D RID: 85837 RVA: 0x00815ACC File Offset: 0x00813CCC
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06014F4E RID: 85838 RVA: 0x00815AD3 File Offset: 0x00813CD3
		public override void WriteByte(byte byteToWrite)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06014F4F RID: 85839 RVA: 0x00815ADC File Offset: 0x00813CDC
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					long num = this.m_length - this.m_position;
					if (num > 0L)
					{
						ULS.SendTraceTag(6308307U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Usually dispose is not called with some bytes remaining to be read. Number of bytes left to read {0}", new object[] { num });
					}
					SPForwardOnlySubstream.AdvanceStreamNoSeek(this, num);
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x0400DA45 RID: 55877
		private long m_length;

		// Token: 0x0400DA46 RID: 55878
		private long m_position;
	}
}
