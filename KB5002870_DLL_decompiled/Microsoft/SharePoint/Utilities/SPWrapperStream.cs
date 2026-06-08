using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities;

internal class SPWrapperStream : Stream
{
	private Stream m_stream;

	private bool m_ownStream;

	public override bool CanRead => m_stream.CanRead;

	public override bool CanSeek => m_stream.CanSeek;

	public override bool CanTimeout => m_stream.CanTimeout;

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

	internal SPWrapperStream(Stream stream)
		: this(stream, ownStream: true)
	{
	}

	internal SPWrapperStream(Stream stream, bool ownStream)
	{
		m_stream = stream;
		m_ownStream = ownStream;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && m_ownStream)
		{
			m_stream.Dispose();
		}
	}

	public override void Flush()
	{
		m_stream.Flush();
	}

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		return m_stream.BeginRead(buffer, offset, count, callback, state);
	}

	public override int EndRead(IAsyncResult asyncResult)
	{
		return m_stream.EndRead(asyncResult);
	}

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		return m_stream.BeginWrite(buffer, offset, count, callback, state);
	}

	public override void EndWrite(IAsyncResult asyncResult)
	{
		m_stream.EndWrite(asyncResult);
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return m_stream.Seek(offset, origin);
	}

	public override void SetLength(long length)
	{
		m_stream.SetLength(length);
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		return m_stream.Read(buffer, offset, count);
	}

	public override int ReadByte()
	{
		return m_stream.ReadByte();
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		m_stream.Write(buffer, offset, count);
	}

	public override void WriteByte(byte byteToWrite)
	{
		m_stream.WriteByte(byteToWrite);
	}

	public override string ToString()
	{
		return m_stream.ToString();
	}

	public override bool Equals(object obj)
	{
		return m_stream.Equals(obj);
	}

	public override int GetHashCode()
	{
		return m_stream.GetHashCode();
	}
}
