using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ApplicationRuntime;

public class HttpOutputInspectionStream : Stream
{
	private Stream m_stream;

	private HttpContext m_context;

	private Stopwatch m_StopWatch;

	private long? m_scFirstBytesMilliseconds = null;

	private long m_scLastBytesMilliseconds;

	private long m_BytesNotFlushed;

	private long m_Chunks;

	private bool m_ChunkedEncoding;

	private long m_Flushes;

	public long FirstBytesMilliseconds
	{
		get
		{
			if (m_scFirstBytesMilliseconds.HasValue)
			{
				return m_scFirstBytesMilliseconds.Value;
			}
			return 0L;
		}
	}

	public long LastBytesMilliseconds => m_scLastBytesMilliseconds;

	public override bool CanRead => m_stream.CanRead;

	public override bool CanSeek => m_stream.CanSeek;

	public override bool CanWrite => m_stream.CanWrite;

	public override long Length => m_stream.Length;

	public override long Position
	{
		get
		{
			return m_stream.Position;
		}
		set
		{
			m_stream.Position = value;
		}
	}

	public override bool CanTimeout => m_stream.CanTimeout;

	public override int ReadTimeout
	{
		get
		{
			return m_stream.ReadTimeout;
		}
		set
		{
			m_stream.ReadTimeout = value;
		}
	}

	public override int WriteTimeout
	{
		get
		{
			return m_stream.WriteTimeout;
		}
		set
		{
			m_stream.WriteTimeout = value;
		}
	}

	public HttpOutputInspectionStream(Stream ResponseStream, HttpContext context)
	{
		if (m_StopWatch == null)
		{
			m_StopWatch = new Stopwatch();
			m_StopWatch.Start();
		}
		m_context = context;
		m_stream = ResponseStream;
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		return m_stream.Read(buffer, offset, count);
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return m_stream.Seek(offset, origin);
	}

	public override void SetLength(long value)
	{
		m_stream.SetLength(value);
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		m_stream.Write(buffer, offset, count);
		if (!m_scFirstBytesMilliseconds.HasValue)
		{
			m_scFirstBytesMilliseconds = m_StopWatch.ElapsedMilliseconds;
			ULS.SendTraceTag(8778706u, ULSCat.msoulscat_WSS_NetworkTelemetry, ULSTraceLevel.Medium, "Network response writes first byte.");
		}
		m_Chunks++;
		if (0 < m_Flushes && !m_ChunkedEncoding && 1 < m_Chunks)
		{
			m_ChunkedEncoding = true;
			m_Chunks = 1L;
		}
		m_scLastBytesMilliseconds = m_StopWatch.ElapsedMilliseconds;
		m_BytesNotFlushed += count;
		ULS.SendTraceTag(8778707u, ULSCat.msoulscat_WSS_NetworkTelemetry, ULSTraceLevel.VerboseEx, "Network response updates last byte time.");
	}

	public override void Flush()
	{
		m_Flushes++;
		if (0 < m_BytesNotFlushed)
		{
			m_scLastBytesMilliseconds = m_StopWatch.ElapsedMilliseconds;
			m_BytesNotFlushed = 0L;
			ULS.SendTraceTag(8778708u, ULSCat.msoulscat_WSS_NetworkTelemetry, ULSTraceLevel.VerboseEx, "Network response updates last byte time and flushes the stream.");
		}
		m_stream.Flush();
	}

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		return m_stream.BeginRead(buffer, offset, count, callback, state);
	}

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		return m_stream.BeginWrite(buffer, offset, count, callback, state);
	}

	public override void Close()
	{
		if (0 < m_BytesNotFlushed)
		{
			m_scLastBytesMilliseconds = m_StopWatch.ElapsedMilliseconds;
			m_BytesNotFlushed = 0L;
			ULS.SendTraceTag(8778709u, ULSCat.msoulscat_WSS_NetworkTelemetry, ULSTraceLevel.Medium, "Network response updates last byte time and closes the stream.");
		}
		else
		{
			ULS.SendTraceTag(8778710u, ULSCat.msoulscat_WSS_NetworkTelemetry, ULSTraceLevel.Medium, "Network response closes the stream.");
		}
		m_stream.Close();
		m_StopWatch.Stop();
	}

	public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
	{
		return m_stream.CopyToAsync(destination, bufferSize, cancellationToken);
	}

	public override int EndRead(IAsyncResult asyncResult)
	{
		return m_stream.EndRead(asyncResult);
	}

	public override void EndWrite(IAsyncResult asyncResult)
	{
		m_stream.EndWrite(asyncResult);
	}

	public override Task FlushAsync(CancellationToken cancellationToken)
	{
		return m_stream.FlushAsync(cancellationToken);
	}

	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		return m_stream.ReadAsync(buffer, offset, count, cancellationToken);
	}

	public override int ReadByte()
	{
		return m_stream.ReadByte();
	}

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		return m_stream.WriteAsync(buffer, offset, count, cancellationToken);
	}

	public override void WriteByte(byte value)
	{
		m_stream.WriteByte(value);
	}
}
