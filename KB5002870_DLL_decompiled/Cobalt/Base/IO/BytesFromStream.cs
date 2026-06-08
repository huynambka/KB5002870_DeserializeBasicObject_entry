using System.IO;

namespace Cobalt.Base.IO;

public sealed class BytesFromStream : Bytes
{
	private readonly Stream _stream;

	private long _currentPosition;

	public override bool CanRead => _stream.CanRead;

	public override bool CanWrite => _stream.CanWrite;

	public override long Length => _stream.Length;

	public BytesFromStream(Stream stream)
	{
		_stream = stream;
		_stream.Position = 0L;
		_currentPosition = 0L;
	}

	public override void Flush()
	{
		_stream.Flush();
	}

	public override void SetLength(long value)
	{
		_stream.SetLength(value);
	}

	public override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		checked
		{
			lock (_stream)
			{
				if (_currentPosition != (long)rangeToRead.First)
				{
					_stream.Position = (long)rangeToRead.First;
					_currentPosition = (long)rangeToRead.First;
				}
				int num = _stream.Read(buffer, offset, (int)rangeToRead.Length);
				_currentPosition += num;
				return num;
			}
		}
	}

	public override void Write(Range rangeToWrite, byte[] buffer, int offset)
	{
		checked
		{
			lock (_stream)
			{
				if (_currentPosition != (long)rangeToWrite.First)
				{
					_stream.Position = (long)rangeToWrite.First;
					_currentPosition = (long)rangeToWrite.First;
				}
				_stream.Write(buffer, offset, (int)rangeToWrite.Length);
				_currentPosition += (int)rangeToWrite.Length;
			}
		}
	}

	public override void EnsureConnected()
	{
	}
}
