using System;
using Cobalt.Base.IO;

namespace Cobalt.BitTwiddle;

public class BitReader
{
	private readonly CobaltBinaryReader _reader;

	private ulong _bufferedBits;

	private int _countOfBufferedBits;

	public bool IsBufferEmpty => _countOfBufferedBits == 0;

	public BitReader(CobaltBinaryReader reader)
	{
		_reader = reader;
	}

	public ulong ReadBits(int bitsToRead)
	{
		if (bitsToRead < 0 || bitsToRead > 64)
		{
			throw new ArgumentException("bitsToRead must be > 0 and <= 64");
		}
		ulong num = 0uL;
		int num2 = 0;
		checked
		{
			while (num2 < bitsToRead)
			{
				int num3 = bitsToRead - num2;
				num |= (_bufferedBits & Utils.MaxValueForBitCount(num3)) << num2;
				int num4 = Math.Min(num3, _countOfBufferedBits);
				_bufferedBits >>= num4;
				_countOfBufferedBits -= num4;
				num2 += num4;
				while (_countOfBufferedBits < bitsToRead - num2)
				{
					_bufferedBits |= unchecked((ulong)_reader.ReadByte()) << _countOfBufferedBits;
					_countOfBufferedBits += 8;
				}
			}
			return num;
		}
	}

	public bool CanRead(int bitsToRead, long readerLimit)
	{
		if (bitsToRead <= _countOfBufferedBits)
		{
			return true;
		}
		checked
		{
			int num = bitsToRead - _countOfBufferedBits;
			int num2 = ((unchecked(num / 8) + unchecked(num % 8) > 0) ? 1 : 0);
			return _reader.LogicalPosition + num2 <= readerLimit;
		}
	}
}
