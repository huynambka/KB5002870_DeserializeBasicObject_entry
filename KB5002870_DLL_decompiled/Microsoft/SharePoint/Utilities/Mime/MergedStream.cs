using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Mime;

internal class MergedStream : Stream
{
	private bool m_isOpen;

	private List<Stream> m_streams;

	private int m_currentStreamIndex;

	public override bool CanRead => true;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

	public override long Length
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override long Position
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public MergedStream()
	{
		m_isOpen = true;
		m_streams = new List<Stream>();
	}

	public override void Flush()
	{
		throw new NotSupportedException();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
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
		if (buffer.Length - offset < count)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if (count == 0)
		{
			return 0;
		}
		if (!m_isOpen)
		{
			throw new ObjectDisposedException(null);
		}
		int result = 0;
		while (m_currentStreamIndex < m_streams.Count && (result = m_streams[m_currentStreamIndex].Read(buffer, offset, count)) == 0)
		{
			m_currentStreamIndex++;
		}
		return result;
	}

	public override int ReadByte()
	{
		if (!m_isOpen)
		{
			throw new ObjectDisposedException(null);
		}
		int num = -1;
		if (m_currentStreamIndex < m_streams.Count)
		{
			num = m_streams[m_currentStreamIndex].ReadByte();
			if (num == -1)
			{
				m_currentStreamIndex++;
				if (m_currentStreamIndex < m_streams.Count)
				{
					num = m_streams[m_currentStreamIndex].ReadByte();
				}
			}
		}
		return num;
	}

	public override long Seek(long offset, SeekOrigin origin)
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

	protected void AddStream(Stream stream)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		m_streams.Add(stream);
	}

	protected override void Dispose(bool disposing)
	{
		if (m_isOpen)
		{
			if (disposing && m_streams != null)
			{
				foreach (Stream stream in m_streams)
				{
					stream.Dispose();
				}
				m_streams = null;
			}
			m_isOpen = false;
		}
		base.Dispose(disposing);
	}
}
