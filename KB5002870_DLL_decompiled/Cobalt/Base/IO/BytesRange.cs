using System;

namespace Cobalt.Base.IO;

public sealed class BytesRange : Bytes
{
	private readonly Bytes _bytes;

	private readonly Range _range;

	private readonly bool _readOnly;

	public override bool CanRead => _bytes.CanRead;

	public override bool CanWrite
	{
		get
		{
			if (_bytes.CanRead)
			{
				return !_readOnly;
			}
			return false;
		}
	}

	public override long Length => checked((long)_range.Length);

	public BytesRange(Bytes bytes, Range range, bool readOnly = false)
	{
		_bytes = bytes;
		_range = range;
		_readOnly = readOnly;
	}

	public override void Flush()
	{
		_bytes.Flush();
	}

	public override void SetLength(long value)
	{
		if (_readOnly)
		{
			throw new NotSupportedException("Bytes is read-only");
		}
		if (value != checked((long)_range.Length))
		{
			throw new NotSupportedException("Bytes is a fixed length");
		}
	}

	public override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		checked
		{
			Range rangeToRead2 = Range.Intersection(Range.CreateFromFirstAndSize(_range.First + rangeToRead.First, rangeToRead.Length), _range);
			if (rangeToRead2.IsNil)
			{
				return 0;
			}
			int num = _bytes.Read(rangeToRead2, buffer, offset);
			if (num == 0)
			{
				int num2 = offset + (int)rangeToRead2.Length;
				for (int i = offset; i < num2; i++)
				{
					Buffer.SetByte(buffer, i, 0);
				}
				num = (int)rangeToRead2.Length;
			}
			return num;
		}
	}

	public override void Write(Range rangeToWrite, byte[] buffer, int offset)
	{
		if (_readOnly)
		{
			throw new NotSupportedException("Bytes is read-only");
		}
		Range range = Range.Intersection(Range.CreateFromFirstAndSize(checked(_range.First + rangeToWrite.First), rangeToWrite.Length), _range);
		if (!_range.Contains(range))
		{
			throw new NotSupportedException("Bytes is a fixed length");
		}
		_bytes.Write(range, buffer, offset);
	}

	public override void EnsureConnected()
	{
		_bytes.EnsureConnected();
	}
}
