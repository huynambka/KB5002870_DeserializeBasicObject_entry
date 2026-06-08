using System;
using System.Data.SqlTypes;
using System.IO;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db;

internal class SqlBytesStreamWrapper : Stream
{
	private SqlBytes bytes;

	private long location;

	public override bool CanRead => true;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

	public override long Length => bytes.Length;

	public override long Position
	{
		get
		{
			return location;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public SqlBytesStreamWrapper(SqlBytes inBytes)
	{
		bytes = inBytes;
		location = 0L;
	}

	public override void Flush()
	{
		throw new NotSupportedException();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		int num = (int)bytes.Read(location, buffer, offset, count);
		location += num;
		return num;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		switch (origin)
		{
		case SeekOrigin.Begin:
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			location = offset;
			return location;
		case SeekOrigin.Current:
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			location += offset;
			return location;
		case SeekOrigin.End:
			if (offset > 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			location = Length + offset;
			return location;
		default:
			throw new InvalidProgramException();
		}
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}
}
