using System;
using System.IO;

namespace Microsoft.SharePoint.Client;

internal class PeekableReadonlyStream : Stream
{
	internal const int EOF = -1;

	private int m_count;

	private Stream m_stream;

	private int m_bufferSize;

	private byte[] m_buffer;

	private int m_bufferCount;

	private int m_bufferOffset;

	public int BufferSize => m_bufferSize;

	public override bool CanRead => m_stream.CanRead;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

	public override long Length => m_stream.Length;

	public override long Position
	{
		get
		{
			return m_count;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public PeekableReadonlyStream(Stream stream)
		: this(stream, 1024)
	{
	}

	public PeekableReadonlyStream(Stream stream, int bufferSize)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (bufferSize <= 0)
		{
			throw Utility.GetArgumentException("bufferSize");
		}
		m_bufferSize = bufferSize;
		m_buffer = new byte[m_bufferSize];
		m_stream = stream;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException();
	}

	public override void Flush()
	{
		throw new NotSupportedException();
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}

	public override void Close()
	{
		base.Close();
		m_stream.Close();
	}

	public int PeekByte()
	{
		return PeekByte(0);
	}

	public int PeekByte(int position)
	{
		if (position > m_bufferSize)
		{
			throw new ArgumentOutOfRangeException("position");
		}
		if (m_bufferOffset + position < m_bufferCount)
		{
			return m_buffer[m_bufferOffset + position];
		}
		FillBuffer();
		if (m_bufferOffset + position < m_bufferCount)
		{
			return m_buffer[m_bufferOffset + position];
		}
		return -1;
	}

	public override int ReadByte()
	{
		int result;
		if (m_bufferOffset < m_bufferCount)
		{
			result = m_buffer[m_bufferOffset];
			m_bufferOffset++;
			m_count++;
			return result;
		}
		result = m_stream.ReadByte();
		if (result != -1)
		{
			m_count++;
		}
		return result;
	}

	public int Peek(byte[] buffer, int count)
	{
		if (count > m_bufferSize)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		int i;
		for (i = 0; m_bufferOffset + i < m_bufferCount && i < count; i++)
		{
			buffer[i] = m_buffer[m_bufferOffset + i];
		}
		if (count > i)
		{
			FillBuffer();
			for (; m_bufferOffset + i < m_bufferCount && i < count; i++)
			{
				buffer[i] = m_buffer[m_bufferOffset + i];
			}
		}
		return i;
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		int num = 0;
		while (m_bufferOffset < m_bufferCount && num < count)
		{
			buffer[num + offset] = m_buffer[m_bufferOffset];
			num++;
			m_bufferOffset++;
			m_count++;
		}
		int num2;
		while (num < count && (num2 = m_stream.Read(buffer, num + offset, count - num)) > 0)
		{
			num += num2;
			m_count += num2;
		}
		return num;
	}

	private void FillBuffer()
	{
		for (int i = m_bufferOffset; i < m_bufferCount; i++)
		{
			m_buffer[i - m_bufferOffset] = m_buffer[i];
		}
		m_bufferCount -= m_bufferOffset;
		m_bufferOffset = 0;
		int num;
		while (m_bufferCount < m_bufferSize && (num = m_stream.Read(m_buffer, m_bufferCount, m_bufferSize - m_bufferCount)) > 0)
		{
			m_bufferCount += num;
		}
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			m_stream.Dispose();
		}
	}
}
