using System;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Client.Rest;

internal class OutputChunkStream : Stream
{
	private ChunkStreamBuilder m_sb;

	public override bool CanRead => false;

	public override bool CanSeek => false;

	public override bool CanWrite => true;

	public override long Length => m_sb.Length;

	public override long Position
	{
		get
		{
			long length = Length;
			if (length == 0)
			{
				return 0L;
			}
			return length - 1;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public OutputChunkStream(ChunkStreamBuilder sb)
	{
		if (sb == null)
		{
			throw new ArgumentNullException("sb");
		}
		m_sb = sb;
	}

	public override void Flush()
	{
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException();
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		m_sb.Write(buffer, offset, count);
	}

	public override void WriteByte(byte value)
	{
		m_sb.WriteByte(value);
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			m_sb = null;
		}
		base.Dispose(disposing);
	}
}
