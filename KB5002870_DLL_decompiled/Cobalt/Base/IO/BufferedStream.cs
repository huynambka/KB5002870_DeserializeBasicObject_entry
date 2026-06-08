using System.IO;

namespace Cobalt.Base.IO;

public sealed class BufferedStream : Stream
{
	private readonly Stream _baseStream;

	private readonly System.IO.BufferedStream _systemBufferedStream;

	public Stream BaseStream => _baseStream;

	public override bool CanRead => _systemBufferedStream.CanRead;

	public override bool CanSeek => _systemBufferedStream.CanSeek;

	public override bool CanWrite => _systemBufferedStream.CanWrite;

	public override long Length => _systemBufferedStream.Length;

	public override long Position
	{
		get
		{
			return _systemBufferedStream.Position;
		}
		set
		{
			_systemBufferedStream.Position = value;
		}
	}

	public BufferedStream(Stream stream, int bufferSize)
	{
		_baseStream = stream;
		_systemBufferedStream = new System.IO.BufferedStream(stream, bufferSize);
	}

	public override void Flush()
	{
		_systemBufferedStream.Flush();
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return _systemBufferedStream.Seek(offset, origin);
	}

	public override void SetLength(long value)
	{
		_systemBufferedStream.SetLength(value);
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		return _systemBufferedStream.Read(buffer, offset, count);
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		_systemBufferedStream.Write(buffer, offset, count);
	}
}
