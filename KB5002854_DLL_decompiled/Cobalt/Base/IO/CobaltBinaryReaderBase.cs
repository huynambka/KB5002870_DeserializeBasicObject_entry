using System;
using System.IO;
using System.Text;
using Cobalt.BitTwiddle;

namespace Cobalt.Base.IO;

public abstract class CobaltBinaryReaderBase : BinaryReader
{
	private class PlaceholderStreamForBase : Stream
	{
		public static readonly PlaceholderStreamForBase Singleton = new PlaceholderStreamForBase();

		public override bool CanRead => true;

		public override bool CanSeek => false;

		public override bool CanWrite => false;

		public override long Length
		{
			get
			{
				throw new ShipAssertFailedException("Invalid read occurred via System.IO.BinaryReader. This shouldn't happen");
			}
		}

		public override long Position
		{
			get
			{
				throw new ShipAssertFailedException("Invalid read occurred via System.IO.BinaryReader. This shouldn't happen");
			}
			set
			{
				throw new ShipAssertFailedException("Invalid read occurred via System.IO.BinaryReader. This shouldn't happen");
			}
		}

		public override void Flush()
		{
			throw new ShipAssertFailedException("Invalid read occurred via System.IO.BinaryReader. This shouldn't happen");
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new ShipAssertFailedException("Invalid read occurred via System.IO.BinaryReader. This shouldn't happen");
		}

		public override void SetLength(long value)
		{
			throw new ShipAssertFailedException("Invalid read occurred via System.IO.BinaryReader. This shouldn't happen");
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new ShipAssertFailedException("Invalid read occurred via System.IO.BinaryReader. This shouldn't happen");
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new ShipAssertFailedException("Invalid read occurred via System.IO.BinaryReader. This shouldn't happen");
		}
	}

	public const int DefaultBufferSize = 4096;

	public const int PeekSize = 16;

	private readonly byte[] _buffer;

	private bool _bufferActive;

	private int _bufferOffset;

	private int _bufferMax;

	public int BufferSize => _buffer.Length;

	public abstract long LogicalPosition { get; }

	public override Stream BaseStream
	{
		get
		{
			throw new NotSupportedException("BaseStream is not supported");
		}
	}

	protected bool HasBufferedData => _bufferOffset < _bufferMax;

	private int CountOfBytesInBuffer => checked(_bufferMax - _bufferOffset);

	protected CobaltBinaryReaderBase(int bufferSize = 4096)
		: base(PlaceholderStreamForBase.Singleton, new UTF8Encoding(), leaveOpen: true)
	{
		if (bufferSize < 16)
		{
			throw new ArgumentOutOfRangeException("bufferSize");
		}
		_buffer = new byte[bufferSize];
	}

	public bool IsMoreDataAvailable(int amount = 1)
	{
		if (amount > 16)
		{
			throw new ArgumentOutOfRangeException();
		}
		EnsureBuffered(amount, throwIfUnable: false);
		return CountOfBytesInBuffer >= amount;
	}

	public long SeekForward(long amount)
	{
		long num = 0L;
		if (amount < 0)
		{
			throw new InvalidOperationException();
		}
		checked
		{
			int num2 = (int)Math.Min(CountOfBytesInBuffer, amount);
			_bufferOffset += num2;
			num += num2;
			MoveLogicalPositionForward(num2);
			if (amount > num)
			{
				ClearBuffer();
				num += MoveLogicalPositionForward(amount - num);
			}
			return num;
		}
	}

	public Atom ReadAtom(PositiveInt length, bool readExactLength = true)
	{
		if ((ulong)length == 0)
		{
			return Atom.Empty;
		}
		ClearBuffer();
		return ReadAtomInternal((long)length, readExactLength);
	}

	public int ReadBytes(byte[] buffer)
	{
		int num = 0;
		checked
		{
			while (num < buffer.Length)
			{
				int num2 = Read(buffer, num, buffer.Length - num);
				num += num2;
				if (num2 == 0)
				{
					break;
				}
			}
			return num;
		}
	}

	public void ReadBytes(byte[] preallocBuffer, int count, out byte[] readBytes, out int readCount)
	{
		readBytes = ((count <= preallocBuffer.Length) ? preallocBuffer : new byte[count]);
		readCount = 0;
		checked
		{
			while (readCount < count)
			{
				int num = Read(readBytes, readCount, count - readCount);
				readCount += num;
				if (num == 0)
				{
					break;
				}
			}
		}
	}

	public byte[] ReadBytes(byte[] preallocBuffer, int count)
	{
		ReadBytes(preallocBuffer, count, out var readBytes, out var readCount);
		if (readCount != count)
		{
			throw new InvalidDataException("Couldn't read expected number of bytes.");
		}
		return readBytes;
	}

	public void ReadBytesInBlocks(long count, Action<byte[], int> action)
	{
		checked
		{
			using ReusableBuffer reusableBuffer = new ReusableBuffer(count);
			long num = count;
			while (num > 0)
			{
				int num2 = (int)Math.Min(reusableBuffer.Buffer.Length, num);
				byte[] arg = ReadBytes(reusableBuffer.Buffer, num2);
				num -= num2;
				action(arg, num2);
			}
		}
	}

	public ArrayGuid ReadGuid()
	{
		return new ArrayGuid(ReadBytes(16));
	}

	public BitVector64 ReadBits(int countOfBits)
	{
		if (countOfBits > 64 || countOfBits % 8 != 0)
		{
			throw new ArgumentException();
		}
		int num = countOfBits / 8;
		EnsureBuffered(num);
		ulong num2 = 0uL;
		checked
		{
			for (int i = 0; i < num; i++)
			{
				num2 |= unchecked((ulong)_buffer[_bufferOffset]) << i * 8;
				_bufferOffset++;
			}
			MoveLogicalPositionForward(num);
			return new BitVector64(num2, countOfBits);
		}
	}

	public BitVector64 ReadMoreBits(BitVector64 bitsAddTo, int countOfBits)
	{
		if (countOfBits > 64 || countOfBits % 8 != 0)
		{
			throw new ArgumentException();
		}
		if (countOfBits == 0)
		{
			return bitsAddTo;
		}
		int num = countOfBits / 8;
		EnsureBuffered(num);
		ulong num2 = bitsAddTo.Value;
		checked
		{
			for (int i = 0; i < num; i++)
			{
				num2 |= unchecked((ulong)_buffer[_bufferOffset]) << i * 8 + bitsAddTo.BitCount;
				_bufferOffset++;
			}
			MoveLogicalPositionForward(num);
			return new BitVector64(num2, bitsAddTo.BitCount + countOfBits);
		}
	}

	public bool? PeekBoolean()
	{
		if (!EnsureBuffered(1, throwIfUnable: false))
		{
			return null;
		}
		return _buffer[_bufferOffset] != 0;
	}

	public sbyte? PeekSByte()
	{
		if (!EnsureBuffered(1, throwIfUnable: false))
		{
			return null;
		}
		return (sbyte)_buffer[_bufferOffset];
	}

	public byte? PeekByte()
	{
		if (!EnsureBuffered(1, throwIfUnable: false))
		{
			return null;
		}
		return _buffer[_bufferOffset];
	}

	public short? PeekInt16()
	{
		if (!EnsureBuffered(2, throwIfUnable: false))
		{
			return null;
		}
		return (short)(_buffer[_bufferOffset] | (_buffer[_bufferOffset + 1] << 8));
	}

	public ushort? PeekUInt16()
	{
		if (!EnsureBuffered(2, throwIfUnable: false))
		{
			return null;
		}
		return (ushort)(_buffer[_bufferOffset] | (_buffer[_bufferOffset + 1] << 8));
	}

	public int? PeekInt32()
	{
		if (!EnsureBuffered(4, throwIfUnable: false))
		{
			return null;
		}
		return _buffer[_bufferOffset] | (_buffer[_bufferOffset + 1] << 8) | (_buffer[_bufferOffset + 2] << 16) | (_buffer[_bufferOffset + 3] << 24);
	}

	public uint? PeekUInt32()
	{
		if (!EnsureBuffered(4, throwIfUnable: false))
		{
			return null;
		}
		return (uint)(_buffer[_bufferOffset] | (_buffer[_bufferOffset + 1] << 8) | (_buffer[_bufferOffset + 2] << 16) | (_buffer[_bufferOffset + 3] << 24));
	}

	public long? PeekInt64()
	{
		if (!EnsureBuffered(8, throwIfUnable: false))
		{
			return null;
		}
		uint num = (uint)(_buffer[_bufferOffset] | (_buffer[_bufferOffset + 1] << 8) | (_buffer[_bufferOffset + 2] << 16) | (_buffer[_bufferOffset + 3] << 24));
		uint num2 = (uint)(_buffer[_bufferOffset + 4] | (_buffer[_bufferOffset + 5] << 8) | (_buffer[_bufferOffset + 6] << 16) | (_buffer[_bufferOffset + 7] << 24));
		return (long)(((ulong)num2 << 32) | num);
	}

	public ulong? PeekUInt64()
	{
		if (!EnsureBuffered(8, throwIfUnable: false))
		{
			return null;
		}
		uint num = (uint)(_buffer[_bufferOffset] | (_buffer[_bufferOffset + 1] << 8) | (_buffer[_bufferOffset + 2] << 16) | (_buffer[_bufferOffset + 3] << 24));
		uint num2 = (uint)(_buffer[_bufferOffset + 4] | (_buffer[_bufferOffset + 5] << 8) | (_buffer[_bufferOffset + 6] << 16) | (_buffer[_bufferOffset + 7] << 24));
		return ((ulong)num2 << 32) | num;
	}

	public override void Close()
	{
		ClearBuffer();
		base.Close();
	}

	public override int PeekChar()
	{
		throw new NotSupportedException();
	}

	public override int Read()
	{
		throw new NotSupportedException();
	}

	public override char[] ReadChars(int count)
	{
		throw new NotSupportedException();
	}

	public override int Read(char[] buffer, int index, int count)
	{
		throw new NotSupportedException();
	}

	public override int Read(byte[] buffer, int index, int count)
	{
		int num = Math.Min(count, CountOfBytesInBuffer);
		checked
		{
			if (num > 0)
			{
				Buffer.BlockCopy(_buffer, _bufferOffset, buffer, index, num);
				_bufferOffset += num;
				MoveLogicalPositionForward(num);
			}
			if (count - num > 0)
			{
				ClearBuffer();
				while (count - num > 0)
				{
					int num2 = ReadBytesInternal(buffer, index + num, count - num);
					num += num2;
					if (num2 == 0)
					{
						break;
					}
				}
			}
			return num;
		}
	}

	public override byte[] ReadBytes(int count)
	{
		byte[] array = new byte[count];
		checked
		{
			int i;
			int num;
			for (i = 0; i < count; i += num)
			{
				num = Read(array, i, count - i);
				if (num == 0)
				{
					break;
				}
			}
			if (i != array.Length)
			{
				byte[] array2 = new byte[i];
				Buffer.BlockCopy(array, 0, array2, 0, i);
				array = array2;
			}
			return array;
		}
	}

	public override bool ReadBoolean()
	{
		EnsureBuffered(1);
		bool result = _buffer[_bufferOffset] != 0;
		checked
		{
			_bufferOffset++;
			MoveLogicalPositionForward(1L);
			return result;
		}
	}

	public override sbyte ReadSByte()
	{
		EnsureBuffered(1);
		sbyte result = (sbyte)_buffer[_bufferOffset];
		checked
		{
			_bufferOffset++;
			MoveLogicalPositionForward(1L);
			return result;
		}
	}

	public override byte ReadByte()
	{
		EnsureBuffered(1);
		byte result = _buffer[_bufferOffset];
		checked
		{
			_bufferOffset++;
			MoveLogicalPositionForward(1L);
			return result;
		}
	}

	public override short ReadInt16()
	{
		EnsureBuffered(2);
		short result = (short)(_buffer[_bufferOffset] | (_buffer[_bufferOffset + 1] << 8));
		checked
		{
			_bufferOffset += 2;
			MoveLogicalPositionForward(2L);
			return result;
		}
	}

	public override ushort ReadUInt16()
	{
		EnsureBuffered(2);
		ushort result = (ushort)(_buffer[_bufferOffset] | (_buffer[_bufferOffset + 1] << 8));
		checked
		{
			_bufferOffset += 2;
			MoveLogicalPositionForward(2L);
			return result;
		}
	}

	public override int ReadInt32()
	{
		EnsureBuffered(4);
		int result = _buffer[_bufferOffset] | (_buffer[_bufferOffset + 1] << 8) | (_buffer[_bufferOffset + 2] << 16) | (_buffer[_bufferOffset + 3] << 24);
		checked
		{
			_bufferOffset += 4;
			MoveLogicalPositionForward(4L);
			return result;
		}
	}

	public override uint ReadUInt32()
	{
		EnsureBuffered(4);
		uint result = (uint)(_buffer[_bufferOffset] | (_buffer[_bufferOffset + 1] << 8) | (_buffer[_bufferOffset + 2] << 16) | (_buffer[_bufferOffset + 3] << 24));
		checked
		{
			_bufferOffset += 4;
			MoveLogicalPositionForward(4L);
			return result;
		}
	}

	public override long ReadInt64()
	{
		EnsureBuffered(8);
		uint num = (uint)(_buffer[_bufferOffset] | (_buffer[_bufferOffset + 1] << 8) | (_buffer[_bufferOffset + 2] << 16) | (_buffer[_bufferOffset + 3] << 24));
		uint num2 = (uint)(_buffer[_bufferOffset + 4] | (_buffer[_bufferOffset + 5] << 8) | (_buffer[_bufferOffset + 6] << 16) | (_buffer[_bufferOffset + 7] << 24));
		checked
		{
			_bufferOffset += 8;
			MoveLogicalPositionForward(8L);
		}
		return (long)(((ulong)num2 << 32) | num);
	}

	public override ulong ReadUInt64()
	{
		EnsureBuffered(8);
		uint num = (uint)(_buffer[_bufferOffset] | (_buffer[_bufferOffset + 1] << 8) | (_buffer[_bufferOffset + 2] << 16) | (_buffer[_bufferOffset + 3] << 24));
		uint num2 = (uint)(_buffer[_bufferOffset + 4] | (_buffer[_bufferOffset + 5] << 8) | (_buffer[_bufferOffset + 6] << 16) | (_buffer[_bufferOffset + 7] << 24));
		checked
		{
			_bufferOffset += 8;
			MoveLogicalPositionForward(8L);
		}
		return ((ulong)num2 << 32) | num;
	}

	public override char ReadChar()
	{
		EnsureBuffered(2);
		char result = (char)(_buffer[_bufferOffset] | (_buffer[_bufferOffset + 1] << 8));
		checked
		{
			_bufferOffset += 2;
			MoveLogicalPositionForward(2L);
			return result;
		}
	}

	public override float ReadSingle()
	{
		throw new NotSupportedException();
	}

	public override string ReadString()
	{
		throw new NotSupportedException();
	}

	public override decimal ReadDecimal()
	{
		throw new NotSupportedException();
	}

	public override double ReadDouble()
	{
		EnsureBuffered(8);
		double result = BitConverter.ToDouble(_buffer, _bufferOffset);
		checked
		{
			_bufferOffset += 8;
			MoveLogicalPositionForward(8L);
			return result;
		}
	}

	protected override void FillBuffer(int numBytes)
	{
		throw new InvalidOperationException();
	}

	protected override void Dispose(bool disposing)
	{
		ClearBuffer();
		base.Dispose(disposing);
	}

	private bool EnsureBuffered(int countOfBytes, bool throwIfUnable = true)
	{
		checked
		{
			if (_bufferOffset + countOfBytes <= _bufferMax)
			{
				return true;
			}
			if (_bufferOffset + countOfBytes > _buffer.Length)
			{
				int num = _bufferMax - _bufferOffset;
				Buffer.BlockCopy(_buffer, _bufferOffset, _buffer, 0, num);
				_bufferOffset = 0;
				_bufferMax = num;
			}
			if (!_bufferActive)
			{
				StartBufferingRead();
				_bufferActive = true;
			}
			while (_bufferOffset + countOfBytes > _bufferMax)
			{
				int num2 = _bufferOffset + countOfBytes - _bufferMax;
				if (num2 > _buffer.Length - _bufferMax)
				{
					throw new ShipAssertFailedException();
				}
				int num3 = ReadBytesForBuffer(_buffer, _bufferMax, _buffer.Length - _bufferMax);
				if (num3 == 0)
				{
					if (throwIfUnable)
					{
						throw new EndOfStreamException();
					}
					return false;
				}
				_bufferMax += num3;
			}
			return true;
		}
	}

	protected void ClearBuffer()
	{
		if (_bufferActive)
		{
			FinishBufferingRead();
		}
		_bufferActive = false;
		_bufferOffset = 0;
		_bufferMax = 0;
	}

	protected abstract int ReadBytesInternal(byte[] buffer, int offset, int count);

	protected abstract Atom ReadAtomInternal(PositiveInt length, bool readExactLength);

	protected abstract long MoveLogicalPositionForward(long amount);

	protected abstract void StartBufferingRead();

	protected abstract int ReadBytesForBuffer(byte[] buffer, int offset, int count);

	protected abstract void FinishBufferingRead();
}
