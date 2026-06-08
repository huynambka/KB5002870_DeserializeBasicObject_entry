using System;

namespace Cobalt.Base.IO;

public sealed class ReadOnlyBytes : Bytes
{
	private readonly Bytes _bytes;

	private readonly bool _allowDataWrites;

	private readonly bool _allowSetLength;

	public override bool CanRead => _bytes.CanRead;

	public override bool CanWrite => _allowDataWrites;

	public override long Length => _bytes.Length;

	public ReadOnlyBytes(Bytes bytes, bool allowDataWrites = false, bool allowSetLength = false)
	{
		_bytes = bytes;
		_allowDataWrites = allowDataWrites;
		_allowSetLength = allowSetLength;
	}

	public override void Flush()
	{
		if (!_allowDataWrites && !_allowSetLength)
		{
			throw new NotSupportedException("Bytes is read-only");
		}
	}

	public override void SetLength(long value)
	{
		if (value != Length)
		{
			if (!_allowSetLength)
			{
				throw new NotSupportedException("Bytes is read-only");
			}
			_bytes.SetLength(value);
		}
	}

	public override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		return _bytes.Read(rangeToRead, buffer, offset);
	}

	public override void Write(Range rangeToWrite, byte[] buffer, int offset)
	{
		if (!_allowDataWrites)
		{
			throw new NotSupportedException("Bytes is read-only");
		}
		_bytes.Write(rangeToWrite, buffer, offset);
	}

	public override void EnsureConnected()
	{
		_bytes.EnsureConnected();
	}
}
