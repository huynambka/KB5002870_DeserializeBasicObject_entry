using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class SPForwardOnlySubstream : SPWrapperStream
{
	private long m_length;

	private long m_position;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

	public override long Length => m_length;

	public override long Position
	{
		get
		{
			return m_position;
		}
		set
		{
			if (value != m_position)
			{
				throw new InvalidOperationException();
			}
		}
	}

	public static void AdvanceStreamNoSeek(Stream stream, long count)
	{
		byte[] buffer = new byte[65536];
		while (count > 0)
		{
			int num = 65536;
			if (num > count)
			{
				num = (int)count;
			}
			string name = string.Format(CultureInfo.InvariantCulture, "AdvanceStreamNoSeek.Reading {0} bytes from the stream.", new object[1] { num });
			using (new SPMonitoredScope(name, 250u))
			{
				num = stream.Read(buffer, 0, num);
			}
			if (num == 0)
			{
				break;
			}
			count -= num;
		}
	}

	public SPForwardOnlySubstream(Stream stream, long length)
		: base(stream, ownStream: false)
	{
		m_length = length;
		m_position = 0L;
	}

	public override void Flush()
	{
		throw new InvalidOperationException();
	}

	public override int EndRead(IAsyncResult asyncResult)
	{
		int num = base.EndRead(asyncResult);
		m_position += num;
		return num;
	}

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		throw new InvalidOperationException();
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		switch (origin)
		{
		case SeekOrigin.Begin:
			if (offset != m_position)
			{
				throw new InvalidOperationException();
			}
			break;
		case SeekOrigin.Current:
			if (offset != 0)
			{
				throw new InvalidOperationException();
			}
			break;
		case SeekOrigin.End:
			if (offset + m_length != m_position)
			{
				throw new InvalidOperationException();
			}
			break;
		}
		return m_position;
	}

	public override void SetLength(long length)
	{
		if (m_length != length)
		{
			throw new InvalidOperationException();
		}
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		if (m_position + count > m_length)
		{
			count = (int)(m_length - m_position);
		}
		string name = string.Format(CultureInfo.InvariantCulture, "Read : Reading {0} bytes from the stream.", new object[1] { count });
		using (new SPMonitoredScope(name, 250u))
		{
			count = base.Read(buffer, offset, count);
		}
		m_position += count;
		return count;
	}

	public override int ReadByte()
	{
		if (m_position >= m_length)
		{
			return -1;
		}
		int num = base.ReadByte();
		if (num != -1)
		{
			m_position++;
		}
		return num;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new InvalidOperationException();
	}

	public override void WriteByte(byte byteToWrite)
	{
		throw new InvalidOperationException();
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing)
			{
				long num = m_length - m_position;
				if (num > 0)
				{
					ULS.SendTraceTag(6308307u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Usually dispose is not called with some bytes remaining to be read. Number of bytes left to read {0}", num);
				}
				AdvanceStreamNoSeek(this, num);
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}
}
