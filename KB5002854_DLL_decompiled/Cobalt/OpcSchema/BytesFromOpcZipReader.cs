using System;
using Cobalt.Base.IO;

namespace Cobalt.OpcSchema;

internal class BytesFromOpcZipReader : Bytes
{
	private readonly OpcZipReader _opcZipReader;

	public override bool CanRead => true;

	public override bool CanWrite => false;

	public override long Length => checked((long)_opcZipReader.DataLength);

	public BytesFromOpcZipReader(OpcZipReader opcZipReader)
	{
		_opcZipReader = opcZipReader;
	}

	public override void Flush()
	{
		throw new NotSupportedException();
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		return _opcZipReader.ReadData(rangeToRead, buffer, offset);
	}

	public override void Write(Range rangeToWrite, byte[] buffer, int offset)
	{
		throw new NotSupportedException();
	}
}
