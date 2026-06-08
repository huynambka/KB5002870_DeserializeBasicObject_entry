using System.IO;

namespace Microsoft.Office.Access.Server.Application;

internal sealed class LimitingStream : Stream
{
	private Stream m_stream;

	private bool m_owned;

	private long m_limit;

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

	internal LimitingStream(Stream stream, bool owned, long limit)
	{
		m_limit = limit;
		m_owned = owned;
		m_stream = stream;
	}

	internal LimitingStream(Stream stream, long limit)
		: this(stream, owned: false, limit)
	{
	}

	public override void Flush()
	{
		m_stream.Flush();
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
		if (count + m_stream.Length > m_limit)
		{
			throw new StringLimitExceededException();
		}
		m_stream.Write(buffer, offset, count);
	}

	public override void Close()
	{
		base.Close();
		if (m_owned)
		{
			m_stream.Close();
		}
	}
}
