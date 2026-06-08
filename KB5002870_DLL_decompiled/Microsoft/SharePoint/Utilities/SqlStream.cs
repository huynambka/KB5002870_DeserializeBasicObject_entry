using System;
using System.Data;
using System.IO;

namespace Microsoft.SharePoint.Utilities;

internal class SqlStream : Stream
{
	private long position;

	private IDataReader reader;

	private int columnOrdinal;

	private bool disposed;

	private bool ownsReader;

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

	public override long Length
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override bool CanWrite => false;

	public override bool CanSeek => false;

	public override bool CanRead => true;

	public SqlStream(IDataReader reader, string columnName, bool ownsReader)
	{
		position = 0L;
		this.reader = reader;
		columnOrdinal = reader.GetOrdinal(columnName);
		this.ownsReader = ownsReader;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		long bytes = reader.GetBytes(columnOrdinal, position, buffer, offset, count);
		position += bytes;
		return (int)bytes;
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException();
	}

	public override void Flush()
	{
		throw new NotSupportedException();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && !disposed)
		{
			if (ownsReader)
			{
				reader.Dispose();
			}
			disposed = true;
		}
		base.Dispose(disposing);
	}
}
