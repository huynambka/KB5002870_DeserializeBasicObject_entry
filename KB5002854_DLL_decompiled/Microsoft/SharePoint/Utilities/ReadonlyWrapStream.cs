using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities;

internal abstract class ReadonlyWrapStream : Stream
{
	private long m_totalReadCount;

	private bool m_disposed;

	protected abstract Stream UnderlyingStream { get; }

	protected virtual bool OwnUnderlyingStream => true;

	protected Action<long> TotalReadCountAction { get; set; }

	public override bool CanRead => true;

	public override bool CanSeek
	{
		get
		{
			if (UnderlyingStream != null)
			{
				return UnderlyingStream.CanSeek;
			}
			return false;
		}
	}

	public override bool CanWrite => false;

	public override long Length
	{
		get
		{
			if (UnderlyingStream != null)
			{
				return UnderlyingStream.Length;
			}
			throw new NotSupportedException();
		}
	}

	public override long Position
	{
		get
		{
			if (UnderlyingStream != null)
			{
				return UnderlyingStream.Position;
			}
			throw new NotSupportedException();
		}
		set
		{
			if (UnderlyingStream != null)
			{
				UnderlyingStream.Position = value;
				return;
			}
			throw new NotSupportedException();
		}
	}

	public override void Flush()
	{
		throw new NotSupportedException();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		if (UnderlyingStream == null)
		{
			return 0;
		}
		int num = UnderlyingStream.Read(buffer, offset, count);
		m_totalReadCount += num;
		if (num > 0 && TotalReadCountAction != null)
		{
			TotalReadCountAction(m_totalReadCount);
		}
		return num;
	}

	public override int ReadByte()
	{
		if (UnderlyingStream == null)
		{
			return -1;
		}
		int num = UnderlyingStream.ReadByte();
		if (num >= 0)
		{
			m_totalReadCount++;
			if (TotalReadCountAction != null)
			{
				TotalReadCountAction(m_totalReadCount);
			}
		}
		return num;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		if (UnderlyingStream != null)
		{
			return UnderlyingStream.Seek(offset, origin);
		}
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

	protected override void Dispose(bool disposing)
	{
		if (disposing && !m_disposed)
		{
			if (UnderlyingStream != null && OwnUnderlyingStream)
			{
				UnderlyingStream.Dispose();
			}
			m_disposed = true;
		}
		base.Dispose(disposing);
	}
}
