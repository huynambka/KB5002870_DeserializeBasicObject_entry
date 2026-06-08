using System;
using System.IO;

namespace Cobalt.Base.IO;

public class CobaltBinaryReader : CobaltBinaryReaderBase
{
	private readonly CobaltStream _stream;

	private CobaltStream _fork;

	public override long LogicalPosition => _stream.LogicalPosition;

	public long PinnedLogicalPosition => _stream.PinnedLogicalPosition;

	public CobaltBinaryReader(CobaltStream stream, int bufferSize = 4096)
		: base(bufferSize)
	{
		if (bufferSize < 16)
		{
			throw new ArgumentOutOfRangeException("bufferSize");
		}
		_stream = stream;
	}

	public CobaltBinaryReader(ByteData byteData, int bufferSize = 4096)
		: this(byteData.GetAsStream(), bufferSize)
	{
	}

	public CobaltBinaryReader(Stream stream, bool streamIsImmutable = false, int bufferSize = 4096)
		: this(CobaltStream.Get(stream, streamIsImmutable), bufferSize)
	{
	}

	public CobaltBinaryReader(Bytes bytes, PositiveInt initialPosition = default(PositiveInt), int bufferSize = 4096)
		: this(CobaltStream.Get(bytes, initialPosition), bufferSize)
	{
	}

	public CobaltBinaryReader(Atom atom, PositiveInt initialPosition = default(PositiveInt), int bufferSize = 4096)
		: this(CobaltStream.Get(atom, initialPosition), bufferSize)
	{
	}

	protected override int ReadBytesInternal(byte[] buffer, int offset, int count)
	{
		return _stream.Read(buffer, offset, count);
	}

	protected override Atom ReadAtomInternal(PositiveInt length, bool readExactLength)
	{
		return _stream.ReadAtom((long)length, readExactLength);
	}

	protected override long MoveLogicalPositionForward(long amount)
	{
		if (amount <= 0)
		{
			return 0L;
		}
		return _stream.SeekForward(amount);
	}

	protected override void StartBufferingRead()
	{
		if (_fork != null)
		{
			throw new ShipAssertFailedException();
		}
		_fork = _stream.Fork();
	}

	protected override int ReadBytesForBuffer(byte[] buffer, int offset, int count)
	{
		return _fork.Read(buffer, offset, count);
	}

	protected override void FinishBufferingRead()
	{
		if (_fork == null)
		{
			throw new ShipAssertFailedException();
		}
		_fork.Dispose();
		_fork = null;
	}

	public void Pin()
	{
		_stream.Pin();
	}

	public void Unpin()
	{
		_stream.Unpin();
	}

	public void PinnedSeek(long position)
	{
		ClearBuffer();
		_stream.PinnedSeek(position);
	}
}
