using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FAB RID: 4011
	public class HttpOutputInspectionStream : Stream
	{
		// Token: 0x0600A312 RID: 41746 RVA: 0x0041E560 File Offset: 0x0041C760
		public HttpOutputInspectionStream(Stream ResponseStream, HttpContext context)
		{
			if (this.m_StopWatch == null)
			{
				this.m_StopWatch = new Stopwatch();
				this.m_StopWatch.Start();
			}
			this.m_context = context;
			this.m_stream = ResponseStream;
		}

		// Token: 0x170031AE RID: 12718
		// (get) Token: 0x0600A313 RID: 41747 RVA: 0x0041E5A0 File Offset: 0x0041C7A0
		public long FirstBytesMilliseconds
		{
			get
			{
				if (this.m_scFirstBytesMilliseconds != null)
				{
					return this.m_scFirstBytesMilliseconds.Value;
				}
				return 0L;
			}
		}

		// Token: 0x170031AF RID: 12719
		// (get) Token: 0x0600A314 RID: 41748 RVA: 0x0041E5BD File Offset: 0x0041C7BD
		public long LastBytesMilliseconds
		{
			get
			{
				return this.m_scLastBytesMilliseconds;
			}
		}

		// Token: 0x170031B0 RID: 12720
		// (get) Token: 0x0600A315 RID: 41749 RVA: 0x0041E5C5 File Offset: 0x0041C7C5
		public override bool CanRead
		{
			get
			{
				return this.m_stream.CanRead;
			}
		}

		// Token: 0x170031B1 RID: 12721
		// (get) Token: 0x0600A316 RID: 41750 RVA: 0x0041E5D2 File Offset: 0x0041C7D2
		public override bool CanSeek
		{
			get
			{
				return this.m_stream.CanSeek;
			}
		}

		// Token: 0x170031B2 RID: 12722
		// (get) Token: 0x0600A317 RID: 41751 RVA: 0x0041E5DF File Offset: 0x0041C7DF
		public override bool CanWrite
		{
			get
			{
				return this.m_stream.CanWrite;
			}
		}

		// Token: 0x170031B3 RID: 12723
		// (get) Token: 0x0600A318 RID: 41752 RVA: 0x0041E5EC File Offset: 0x0041C7EC
		public override long Length
		{
			get
			{
				return this.m_stream.Length;
			}
		}

		// Token: 0x170031B4 RID: 12724
		// (get) Token: 0x0600A319 RID: 41753 RVA: 0x0041E5F9 File Offset: 0x0041C7F9
		// (set) Token: 0x0600A31A RID: 41754 RVA: 0x0041E606 File Offset: 0x0041C806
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

		// Token: 0x0600A31B RID: 41755 RVA: 0x0041E614 File Offset: 0x0041C814
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this.m_stream.Read(buffer, offset, count);
		}

		// Token: 0x0600A31C RID: 41756 RVA: 0x0041E624 File Offset: 0x0041C824
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.m_stream.Seek(offset, origin);
		}

		// Token: 0x0600A31D RID: 41757 RVA: 0x0041E633 File Offset: 0x0041C833
		public override void SetLength(long value)
		{
			this.m_stream.SetLength(value);
		}

		// Token: 0x0600A31E RID: 41758 RVA: 0x0041E644 File Offset: 0x0041C844
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.m_stream.Write(buffer, offset, count);
			if (this.m_scFirstBytesMilliseconds == null)
			{
				this.m_scFirstBytesMilliseconds = new long?(this.m_StopWatch.ElapsedMilliseconds);
				ULS.SendTraceTag(8778706U, ULSCat.msoulscat_WSS_NetworkTelemetry, ULSTraceLevel.Medium, "Network response writes first byte.");
			}
			this.m_Chunks += 1L;
			if (0L < this.m_Flushes && !this.m_ChunkedEncoding && 1L < this.m_Chunks)
			{
				this.m_ChunkedEncoding = true;
				this.m_Chunks = 1L;
			}
			this.m_scLastBytesMilliseconds = this.m_StopWatch.ElapsedMilliseconds;
			this.m_BytesNotFlushed += (long)count;
			ULS.SendTraceTag(8778707U, ULSCat.msoulscat_WSS_NetworkTelemetry, ULSTraceLevel.VerboseEx, "Network response updates last byte time.");
		}

		// Token: 0x0600A31F RID: 41759 RVA: 0x0041E70C File Offset: 0x0041C90C
		public override void Flush()
		{
			this.m_Flushes += 1L;
			if (0L < this.m_BytesNotFlushed)
			{
				this.m_scLastBytesMilliseconds = this.m_StopWatch.ElapsedMilliseconds;
				this.m_BytesNotFlushed = 0L;
				ULS.SendTraceTag(8778708U, ULSCat.msoulscat_WSS_NetworkTelemetry, ULSTraceLevel.VerboseEx, "Network response updates last byte time and flushes the stream.");
			}
			this.m_stream.Flush();
		}

		// Token: 0x0600A320 RID: 41760 RVA: 0x0041E76F File Offset: 0x0041C96F
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.m_stream.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x0600A321 RID: 41761 RVA: 0x0041E783 File Offset: 0x0041C983
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.m_stream.BeginWrite(buffer, offset, count, callback, state);
		}

		// Token: 0x170031B5 RID: 12725
		// (get) Token: 0x0600A322 RID: 41762 RVA: 0x0041E797 File Offset: 0x0041C997
		public override bool CanTimeout
		{
			get
			{
				return this.m_stream.CanTimeout;
			}
		}

		// Token: 0x0600A323 RID: 41763 RVA: 0x0041E7A4 File Offset: 0x0041C9A4
		public override void Close()
		{
			if (0L < this.m_BytesNotFlushed)
			{
				this.m_scLastBytesMilliseconds = this.m_StopWatch.ElapsedMilliseconds;
				this.m_BytesNotFlushed = 0L;
				ULS.SendTraceTag(8778709U, ULSCat.msoulscat_WSS_NetworkTelemetry, ULSTraceLevel.Medium, "Network response updates last byte time and closes the stream.");
			}
			else
			{
				ULS.SendTraceTag(8778710U, ULSCat.msoulscat_WSS_NetworkTelemetry, ULSTraceLevel.Medium, "Network response closes the stream.");
			}
			this.m_stream.Close();
			this.m_StopWatch.Stop();
		}

		// Token: 0x0600A324 RID: 41764 RVA: 0x0041E818 File Offset: 0x0041CA18
		public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
		{
			return this.m_stream.CopyToAsync(destination, bufferSize, cancellationToken);
		}

		// Token: 0x0600A325 RID: 41765 RVA: 0x0041E828 File Offset: 0x0041CA28
		public override int EndRead(IAsyncResult asyncResult)
		{
			return this.m_stream.EndRead(asyncResult);
		}

		// Token: 0x0600A326 RID: 41766 RVA: 0x0041E836 File Offset: 0x0041CA36
		public override void EndWrite(IAsyncResult asyncResult)
		{
			this.m_stream.EndWrite(asyncResult);
		}

		// Token: 0x0600A327 RID: 41767 RVA: 0x0041E844 File Offset: 0x0041CA44
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return this.m_stream.FlushAsync(cancellationToken);
		}

		// Token: 0x0600A328 RID: 41768 RVA: 0x0041E852 File Offset: 0x0041CA52
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return this.m_stream.ReadAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x0600A329 RID: 41769 RVA: 0x0041E864 File Offset: 0x0041CA64
		public override int ReadByte()
		{
			return this.m_stream.ReadByte();
		}

		// Token: 0x170031B6 RID: 12726
		// (get) Token: 0x0600A32A RID: 41770 RVA: 0x0041E871 File Offset: 0x0041CA71
		// (set) Token: 0x0600A32B RID: 41771 RVA: 0x0041E87E File Offset: 0x0041CA7E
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

		// Token: 0x0600A32C RID: 41772 RVA: 0x0041E88C File Offset: 0x0041CA8C
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return this.m_stream.WriteAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x0600A32D RID: 41773 RVA: 0x0041E89E File Offset: 0x0041CA9E
		public override void WriteByte(byte value)
		{
			this.m_stream.WriteByte(value);
		}

		// Token: 0x170031B7 RID: 12727
		// (get) Token: 0x0600A32E RID: 41774 RVA: 0x0041E8AC File Offset: 0x0041CAAC
		// (set) Token: 0x0600A32F RID: 41775 RVA: 0x0041E8B9 File Offset: 0x0041CAB9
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

		// Token: 0x04005DB0 RID: 23984
		private Stream m_stream;

		// Token: 0x04005DB1 RID: 23985
		private HttpContext m_context;

		// Token: 0x04005DB2 RID: 23986
		private Stopwatch m_StopWatch;

		// Token: 0x04005DB3 RID: 23987
		private long? m_scFirstBytesMilliseconds = null;

		// Token: 0x04005DB4 RID: 23988
		private long m_scLastBytesMilliseconds;

		// Token: 0x04005DB5 RID: 23989
		private long m_BytesNotFlushed;

		// Token: 0x04005DB6 RID: 23990
		private long m_Chunks;

		// Token: 0x04005DB7 RID: 23991
		private bool m_ChunkedEncoding;

		// Token: 0x04005DB8 RID: 23992
		private long m_Flushes;
	}
}
