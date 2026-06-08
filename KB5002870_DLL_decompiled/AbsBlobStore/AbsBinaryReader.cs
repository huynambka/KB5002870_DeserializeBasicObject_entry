using System;
using System.IO;
using AbsBlobStore.BitTwiddle;

namespace AbsBlobStore;

public sealed class AbsBinaryReader : BinaryReader
{
	private readonly Stream _stream;

	private readonly long _streamLength;

	private long _streamPosition;

	private ulong _value;

	private int _bitsRead;

	private ulong _bitsReadMask;

	private int _bytesPrefetched;

	private long _prefetchPos;

	public override Stream BaseStream
	{
		get
		{
			throw new NotSupportedException("BaseStream is not supported");
		}
	}

	public long Length => _streamLength;

	public long Position
	{
		get
		{
			if (_bytesPrefetched <= 0)
			{
				return _streamPosition;
			}
			checked
			{
				return _prefetchPos + unchecked(_bitsRead / 8);
			}
		}
		set
		{
			_bytesPrefetched = 0;
			_bitsRead = 0;
			_bitsReadMask = 0uL;
			_value = 0uL;
			_prefetchPos = 0L;
			_streamPosition = value;
			_stream.Position = value;
		}
	}

	public int BitsRead => _bitsRead;

	public ulong this[BitAccessor64.Field field] => (Value >> field.BitPosition) & field.MaxValue;

	public ulong Value => _value & _bitsReadMask;

	public AbsBinaryReader(Stream stream)
		: base(stream)
	{
		_stream = stream;
		_streamLength = stream.Length;
		_streamPosition = stream.Position;
	}

	public override int PeekChar()
	{
		FinishBitReader();
		return base.PeekChar();
	}

	public override int Read()
	{
		return checked((int)StartAndReadBits(32));
	}

	public override bool ReadBoolean()
	{
		FinishBitReader();
		bool result = base.ReadBoolean();
		checked
		{
			_streamPosition++;
			return result;
		}
	}

	public override byte ReadByte()
	{
		return checked((byte)StartAndReadBits(8));
	}

	public override sbyte ReadSByte()
	{
		return checked((sbyte)StartAndReadBits(8));
	}

	public override char ReadChar()
	{
		return (char)checked((ushort)StartAndReadBits(16));
	}

	public override short ReadInt16()
	{
		return checked((short)StartAndReadBits(16));
	}

	public override ushort ReadUInt16()
	{
		return checked((ushort)StartAndReadBits(16));
	}

	public override int ReadInt32()
	{
		return checked((int)StartAndReadBits(32));
	}

	public override uint ReadUInt32()
	{
		return checked((uint)StartAndReadBits(32));
	}

	public override long ReadInt64()
	{
		return checked((long)StartAndReadBits(64));
	}

	public override ulong ReadUInt64()
	{
		return StartAndReadBits(64);
	}

	public override float ReadSingle()
	{
		FinishBitReader();
		float result = base.ReadSingle();
		checked
		{
			_streamPosition += 4L;
			return result;
		}
	}

	public override double ReadDouble()
	{
		FinishBitReader();
		double result = base.ReadDouble();
		checked
		{
			_streamPosition += 8L;
			return result;
		}
	}

	public override decimal ReadDecimal()
	{
		FinishBitReader();
		decimal result = base.ReadDecimal();
		checked
		{
			_streamPosition += 16L;
			return result;
		}
	}

	public override string ReadString()
	{
		FinishBitReader();
		string result = base.ReadString();
		_streamPosition = _stream.Position;
		return result;
	}

	public override int Read(char[] buffer, int index, int count)
	{
		FinishBitReader();
		int num = Read(buffer, index, count);
		checked
		{
			_streamPosition += num;
			return num;
		}
	}

	public override char[] ReadChars(int count)
	{
		FinishBitReader();
		char[] array = base.ReadChars(count);
		checked
		{
			_streamPosition += 2 * array.Length;
			return array;
		}
	}

	public override int Read(byte[] buffer, int index, int count)
	{
		FinishBitReader();
		int num = base.Read(buffer, index, count);
		checked
		{
			_streamPosition += num;
			return num;
		}
	}

	public override byte[] ReadBytes(int count)
	{
		FinishBitReader();
		byte[] array = base.ReadBytes(count);
		checked
		{
			_streamPosition += array.Length;
			return array;
		}
	}

	public void Seek(long offset, SeekOrigin seekOrigin)
	{
		_bytesPrefetched = 0;
		_bitsRead = 0;
		_bitsReadMask = 0uL;
		_value = 0uL;
		_prefetchPos = 0L;
		_stream.Seek(offset, seekOrigin);
		_streamPosition = _stream.Position;
	}

	public void SeekForward(long count)
	{
		FinishBitReader();
		checked
		{
			_streamPosition += count;
			_stream.Seek(count, SeekOrigin.Current);
		}
	}

	public void StartReadBits()
	{
		_value = ((_bitsRead == 64) ? 0 : (_value >> _bitsRead));
		checked
		{
			_bytesPrefetched -= unchecked(_bitsRead / 8);
			_prefetchPos += unchecked(_bitsRead / 8);
			_bitsRead = 0;
			_bitsReadMask = 0uL;
		}
	}

	public ulong StartAndReadBits(int bits)
	{
		if (bits > 64 || bits % 8 != 0)
		{
			throw new ArgumentException("Invalid no. of bits", "bits");
		}
		_value = ((_bitsRead == 64) ? 0 : (_value >> _bitsRead));
		checked
		{
			_bytesPrefetched -= unchecked(_bitsRead / 8);
			_prefetchPos += unchecked(_bitsRead / 8);
			_bitsRead = bits;
			_bitsReadMask = ((_bitsRead == 64) ? ulong.MaxValue : (unchecked((ulong)(1L << _bitsRead)) - 1uL));
			int num = unchecked(_bitsRead / 8);
			if (_bytesPrefetched < num)
			{
				Prefetch(num - _bytesPrefetched);
			}
			return _value & _bitsReadMask;
		}
	}

	public void ReadBits(int bits)
	{
		if (checked(_bitsRead + bits) > 64 || bits % 8 != 0)
		{
			throw new ArgumentException("Invalid no. of bits", "bits");
		}
		checked
		{
			_bitsRead += bits;
			_bitsReadMask = ((_bitsRead == 64) ? ulong.MaxValue : (unchecked((ulong)(1L << _bitsRead)) - 1uL));
			int num = unchecked(_bitsRead / 8);
			if (_bytesPrefetched < num)
			{
				Prefetch(num - _bytesPrefetched);
			}
		}
	}

	private void Prefetch(int bytesToPrefetch)
	{
		if (_bytesPrefetched == 0)
		{
			_prefetchPos = _streamPosition;
		}
		checked
		{
			bytesToPrefetch = Math.Max(bytesToPrefetch, (int)Math.Min(4L, _streamLength - _streamPosition));
			while (bytesToPrefetch > 0)
			{
				if (bytesToPrefetch >= 4)
				{
					_value |= unchecked((ulong)base.ReadUInt32()) << _bytesPrefetched * 8;
					_streamPosition += 4L;
					bytesToPrefetch -= 4;
					_bytesPrefetched += 4;
					continue;
				}
				if (bytesToPrefetch >= 2)
				{
					_value |= unchecked((ulong)base.ReadUInt16()) << _bytesPrefetched * 8;
					_streamPosition += 2L;
					bytesToPrefetch -= 2;
					_bytesPrefetched += 2;
					continue;
				}
				if (bytesToPrefetch >= 1)
				{
					_value |= unchecked((ulong)base.ReadByte()) << _bytesPrefetched * 8;
					_streamPosition++;
					bytesToPrefetch--;
					_bytesPrefetched++;
					continue;
				}
				throw new CatastrophicBugException();
			}
		}
	}

	private void FinishBitReader()
	{
		checked
		{
			if (_bytesPrefetched > 0)
			{
				long num = _bytesPrefetched - unchecked(_bitsRead / 8);
				if (num > 0)
				{
					_stream.Seek(-num, SeekOrigin.Current);
					_streamPosition -= num;
				}
				_bytesPrefetched = 0;
				_bitsRead = 0;
				_bitsReadMask = 0uL;
				_value = 0uL;
				_prefetchPos = 0L;
			}
		}
	}
}
