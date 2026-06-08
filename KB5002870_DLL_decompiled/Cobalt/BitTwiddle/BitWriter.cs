using System;
using Cobalt.Base.IO;

namespace Cobalt.BitTwiddle;

public class BitWriter
{
	private readonly CobaltBinaryWriter _writer;

	private byte _bufferedWriteBits;

	private int _countOfBufferedWriteBits;

	public bool IsBufferEmpty => _countOfBufferedWriteBits == 0;

	public BitWriter(CobaltBinaryWriter writer)
	{
		_writer = writer;
	}

	public void WriteBits(ulong value, int bitsToWrite)
	{
		if (bitsToWrite < 0 || bitsToWrite > 64)
		{
			throw new ArgumentException("bitsToWrite must be > 0 and <= 64");
		}
		if (value > Utils.MaxValueForBitCount(bitsToWrite))
		{
			throw new ArgumentException("value exceeds maximum value for bit count");
		}
		checked
		{
			while (bitsToWrite > 0)
			{
				int num = Math.Min(bitsToWrite, 8 - _countOfBufferedWriteBits);
				_bufferedWriteBits |= (byte)((value & Utils.MaxValueForBitCount(num)) << _countOfBufferedWriteBits);
				value >>= num;
				_countOfBufferedWriteBits += num;
				bitsToWrite -= num;
				if (_countOfBufferedWriteBits >= 8)
				{
					_writer.Write(_bufferedWriteBits);
					_bufferedWriteBits = 0;
					_countOfBufferedWriteBits = 0;
				}
			}
		}
	}
}
