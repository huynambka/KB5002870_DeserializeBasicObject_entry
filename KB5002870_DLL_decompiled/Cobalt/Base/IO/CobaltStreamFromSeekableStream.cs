using System;
using System.IO;

namespace Cobalt.Base.IO;

public sealed class CobaltStreamFromSeekableStream : CobaltStreamOnRandomAccessStorageWithPosition
{
	private readonly Stream _stream;

	private bool _manageStreamPosition;

	private long _position;

	public override bool CanRead => true;

	public override bool CanWrite => false;

	public override bool IsFixedLength => true;

	protected override long InternalPosition
	{
		get
		{
			if (!_manageStreamPosition)
			{
				return _stream.Position;
			}
			return _position;
		}
		set
		{
			if (_manageStreamPosition)
			{
				_position = value;
			}
			else
			{
				_stream.Position = value;
			}
		}
	}

	protected override long InternalLength => _stream.Length;

	public CobaltStreamFromSeekableStream(Stream stream)
	{
		if (!stream.CanSeek)
		{
			throw new ArgumentException("Stream must be seekable");
		}
		_stream = stream;
		_manageStreamPosition = false;
	}

	private CobaltStreamFromSeekableStream(Stream stream, bool manageStreamPosition)
	{
		if (!stream.CanSeek)
		{
			throw new ArgumentException("Stream must be seekable");
		}
		_stream = stream;
		_manageStreamPosition = manageStreamPosition;
		if (_manageStreamPosition)
		{
			_position = stream.Position;
		}
	}

	public override void Flush()
	{
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		checked
		{
			if (_manageStreamPosition)
			{
				_stream.Position = _position;
				int num = _stream.Read(buffer, offset, count);
				_position += num;
				return num;
			}
			return _stream.Read(buffer, offset, count);
		}
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}

	protected override CobaltStream OnFork(long? position = null)
	{
		if (!_manageStreamPosition)
		{
			_position = _stream.Position;
			_manageStreamPosition = true;
		}
		return new CobaltStreamFromSeekableStream(_stream, _manageStreamPosition);
	}

	public override Atom ReadAtom(long length, bool readExactLength = true)
	{
		if (length == 0)
		{
			return Atom.Empty;
		}
		AtomBuilder atomBuilder = new AtomBuilder(length);
		atomBuilder.AppendStream(this, length, readExactLength);
		return atomBuilder.FinishBuild();
	}
}
