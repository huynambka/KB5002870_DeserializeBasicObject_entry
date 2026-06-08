using System;

namespace Cobalt.Base.IO;

public sealed class StreamFromBytes : StreamBase
{
	private readonly Bytes _bytes;

	private readonly bool _readOnly;

	public Bytes Bytes => _bytes;

	public Atom TheAtom => _bytes as Atom;

	public override bool CanRead => _bytes.CanRead;

	public override bool CanWrite
	{
		get
		{
			if (_bytes.CanWrite)
			{
				return !_readOnly;
			}
			return false;
		}
	}

	public override long Length => _bytes.Length;

	public StreamFromBytes(Bytes bytes, PositiveInt initialPosition = default(PositiveInt), bool readOnly = false)
	{
		if (bytes == null)
		{
			throw new ArgumentNullException();
		}
		_bytes = bytes;
		Position = (long)initialPosition;
		_readOnly = readOnly;
	}

	public override void Flush()
	{
		if (_readOnly)
		{
			throw new InvalidOperationException("Stream is R/O");
		}
		_bytes.Flush();
	}

	public override void SetLength(long value)
	{
		if (_readOnly)
		{
			throw new InvalidOperationException("Stream is R/O");
		}
		_bytes.SetLength(value);
	}

	protected override int OnRead(Range rangeToRead, byte[] buffer, int offset)
	{
		return _bytes.Read(rangeToRead, buffer, offset);
	}

	protected override void OnWrite(Range rangeToWrite, byte[] buffer, int offset)
	{
		if (_readOnly)
		{
			throw new InvalidOperationException("Stream is R/O");
		}
		_bytes.Write(rangeToWrite, buffer, offset);
	}
}
