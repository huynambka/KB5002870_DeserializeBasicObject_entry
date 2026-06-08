using System;
using System.IO;

namespace Cobalt.Base.IO;

public class BytesReader
{
	private readonly Stream _stream;

	private ulong _bytesLeftToRead;

	private readonly byte[] _buffer;

	private int _bytesInBuffer;

	public int Count => _bytesInBuffer;

	public BytesReader(Bytes bytes, ulong bytesToRead = ulong.MaxValue, int minBufferSize = 4096)
	{
		_stream = new StreamFromBytes(bytes);
		_bytesLeftToRead = bytesToRead;
		_buffer = new byte[Utils.Min(_bytesLeftToRead, minBufferSize)];
	}

	public BytesReader(Stream stream, ulong bytesToRead = ulong.MaxValue, int minBufferSize = 4096)
	{
		_stream = stream;
		_bytesLeftToRead = bytesToRead;
		_buffer = new byte[Utils.Min(_bytesLeftToRead, minBufferSize)];
	}

	public byte[] GetBytes()
	{
		return _buffer;
	}

	public bool Next(int? ensureReadIfAvailable = null)
	{
		if (_bytesLeftToRead == 0)
		{
			return false;
		}
		if (ensureReadIfAvailable.HasValue && ensureReadIfAvailable.Value > _buffer.Length)
		{
			throw new ArgumentException("ensureReadIfAvailable cannot exceed buffer size", "ensureReadIfAvailable");
		}
		int num = 0;
		int num2 = (ensureReadIfAvailable.HasValue ? ensureReadIfAvailable.Value : _buffer.Length);
		int num3 = 0;
		_bytesInBuffer = 0;
		checked
		{
			do
			{
				num = _stream.Read(_buffer, num3, Utils.Min(_bytesLeftToRead, num2));
				num3 += num;
				num2 -= num;
				_bytesLeftToRead -= (ulong)num;
				_bytesInBuffer += num;
			}
			while (num > 0 && ensureReadIfAvailable.HasValue && _bytesInBuffer < ensureReadIfAvailable.Value);
			return _bytesInBuffer > 0;
		}
	}
}
