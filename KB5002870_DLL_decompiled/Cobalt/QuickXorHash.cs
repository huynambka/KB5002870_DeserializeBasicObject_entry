using System;
using System.IO;
using System.Security.Cryptography;
using Cobalt.PerformanceTracing;

namespace Cobalt;

public class QuickXorHash : HashAlgorithm
{
	public class AggregatingFileHash
	{
		private readonly byte _widthInBits;

		private readonly byte _shift;

		private readonly ulong[] _data;

		private bool _finalized;

		public AggregatingFileHash(byte widthInBits = 160, byte shift = 11)
		{
			if (widthInBits < 8)
			{
				throw new ArgumentException("widthInBytes must be at least 8 bytes");
			}
			_widthInBits = widthInBits;
			_shift = shift;
			checked
			{
				_data = new ulong[unchecked(checked(_widthInBits - 1) / 64) + 1];
				_finalized = false;
			}
		}

		public void ApplyHashOfDataBlock(byte[] hashOfDataBlock, ulong fileOffset)
		{
			using (ComponentTracer.Create(ComponentId.XorHashing, Log.Level.Verbose, "ApplyHashOfDataBlock", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\QuickXorHash.cs", 342))
			{
				if (_finalized)
				{
					throw new InvalidOperationException("SimpleFileHash has already been finalized.");
				}
				int shiftSoFar;
				checked
				{
					shiftSoFar = (int)unchecked(checked(fileOffset * _shift) % _widthInBits);
				}
				int bitsInLastCell = ((_widthInBits % 64 == 0) ? 64 : (_widthInBits % 64));
				HashCoreIfSizeLessOrEqualWidth(hashOfDataBlock, 0, hashOfDataBlock.Length, _data, ref shiftSoFar, 8, bitsInLastCell);
			}
		}

		public byte[] FinalizeHash(ulong? fileLength)
		{
			checked
			{
				using (ComponentTracer.Create(ComponentId.XorHashing, Log.Level.Verbose, "FinalizeHash", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\QuickXorHash.cs", 366))
				{
					if (_finalized)
					{
						throw new InvalidOperationException("AggregatingFileHash has already been finalized.");
					}
					int num = unchecked(checked(_widthInBits - 1) / 8) + 1;
					byte[] array = new byte[num];
					for (int i = 0; i < _data.Length - 1; i++)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(_data[i]), 0, array, i * 8, 8);
					}
					Buffer.BlockCopy(BitConverter.GetBytes(_data[_data.Length - 1]), 0, array, (_data.Length - 1) * 8, array.Length - (_data.Length - 1) * 8);
					if (fileLength.HasValue)
					{
						byte[] bytes = BitConverter.GetBytes(fileLength.Value);
						for (int j = 0; j < bytes.Length; j++)
						{
							ref byte reference = ref array[num - bytes.Length + j];
							reference ^= bytes[j];
						}
					}
					_finalized = true;
					return array;
				}
			}
		}
	}

	private readonly bool _includeLength;

	private readonly int _widthInBits;

	private readonly byte _shift;

	private readonly int _bitsInLastCell;

	private readonly int _threshold;

	private long _lengthSoFar;

	private ulong[] _data;

	private int _shiftSoFar;

	public override int HashSize => _widthInBits;

	public QuickXorHash(bool includeLength)
		: this(includeLength, 160, 11)
	{
	}

	public QuickXorHash(bool includeLength, byte widthInBits, byte shift, int threshold = 600)
	{
		_includeLength = includeLength;
		if (widthInBits % 8 != 0)
		{
			throw new ArgumentException("widthInBits must be multiple of 8");
		}
		_shift = shift;
		_widthInBits = widthInBits;
		_threshold = threshold;
		_bitsInLastCell = ((_widthInBits % 64 == 0) ? 64 : (_widthInBits % 64));
		Initialize();
	}

	public new byte[] ComputeHash(Stream inputStream)
	{
		using (ComponentTracer.Create(ComponentId.XorHashing, Log.Level.Verbose, "ComputeHash", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\QuickXorHash.cs", 48))
		{
			return base.ComputeHash(inputStream);
		}
	}

	protected override void HashCore(byte[] array, int ibStart, int cbSize)
	{
		if (cbSize < _widthInBits)
		{
			HashCoreIfSizeLessOrEqualWidth(array, ibStart, cbSize);
		}
		else if (cbSize < _threshold)
		{
			HashCoreForSmallInput(array, ibStart, cbSize);
		}
		else
		{
			HashCoreForLargeInput(array, ibStart, cbSize);
		}
		checked
		{
			_lengthSoFar += cbSize;
		}
	}

	private static void HashCoreIfSizeLessOrEqualWidth(byte[] array, int ibStart, int cbSize, ulong[] data, ref int shiftSoFar, int shift, int bitsInLastCell)
	{
		int num = shiftSoFar;
		int num2 = num / 64;
		int num3 = num % 64;
		for (int i = 0; i < cbSize; i++)
		{
			bool flag = num2 == data.Length - 1;
			int num4 = (flag ? bitsInLastCell : 64);
			if (num3 <= num4 - 8)
			{
				data[num2] ^= (ulong)array[ibStart + i] << num3;
			}
			else
			{
				int num5 = num2;
				int num6 = ((!flag) ? (num2 + 1) : 0);
				byte b = (byte)(num4 - num3);
				byte b2 = array[ibStart + i];
				data[num5] ^= (ulong)b2 << num3;
				data[num6] ^= (ulong)b2 >> (int)b;
			}
			for (num3 += shift; num3 >= num4; num3 -= num4)
			{
				num2 = ((!flag) ? (num2 + 1) : 0);
			}
		}
		shiftSoFar = num2 * 64 + num3;
	}

	private void HashCoreIfSizeLessOrEqualWidth(byte[] array, int ibStart, int cbSize)
	{
		HashCoreIfSizeLessOrEqualWidth(array, ibStart, cbSize, _data, ref _shiftSoFar, _shift, _bitsInLastCell);
	}

	private void HashCoreForSmallInput(byte[] array, int ibStart, int cbSize)
	{
		int shiftSoFar = _shiftSoFar;
		int num = shiftSoFar / 64;
		int num2 = shiftSoFar % 64;
		int num3 = Math.Min(cbSize, _widthInBits);
		for (int i = 0; i < num3; i++)
		{
			bool flag = num == _data.Length - 1;
			int num4 = (flag ? _bitsInLastCell : 64);
			if (num2 <= num4 - 8)
			{
				for (int j = ibStart + i; j < cbSize + ibStart; j += _widthInBits)
				{
					_data[num] ^= (ulong)array[j] << num2;
				}
			}
			else
			{
				int num5 = num;
				int num6 = ((!flag) ? (num + 1) : 0);
				byte b = (byte)(num4 - num2);
				byte b2 = 0;
				for (int k = ibStart + i; k < cbSize + ibStart; k += _widthInBits)
				{
					b2 ^= array[k];
				}
				_data[num5] ^= (ulong)b2 << num2;
				_data[num6] ^= (ulong)b2 >> (int)b;
			}
			for (num2 += _shift; num2 >= num4; num2 -= num4)
			{
				num = ((!flag) ? (num + 1) : 0);
			}
		}
		_shiftSoFar = (_shiftSoFar + _shift * (cbSize % _widthInBits)) % _widthInBits;
	}

	private void HashCoreForLargeInput(byte[] array, int ibStart, int cbSize)
	{
		bool needsReturn;
		byte[] byteBuffer = HostServices.Current.GetByteBuffer(_widthInBits, out needsReturn);
		int num = cbSize % 8;
		int num2 = cbSize / 8;
		int num3 = ibStart;
		int num4 = 0;
		for (int i = 0; i < _widthInBits; i++)
		{
			byteBuffer[i] = 0;
		}
		for (int j = 0; j < num2; j++)
		{
			byteBuffer[num4++] ^= array[num3++];
			byteBuffer[num4++] ^= array[num3++];
			byteBuffer[num4++] ^= array[num3++];
			byteBuffer[num4++] ^= array[num3++];
			byteBuffer[num4++] ^= array[num3++];
			byteBuffer[num4++] ^= array[num3++];
			byteBuffer[num4++] ^= array[num3++];
			byteBuffer[num4++] ^= array[num3++];
			if (num4 == _widthInBits)
			{
				num4 = 0;
			}
		}
		for (int k = 0; k < num; k++)
		{
			byteBuffer[num4++] ^= array[ibStart + cbSize - num + k];
		}
		HashCoreIfSizeLessOrEqualWidth(byteBuffer, 0, _widthInBits);
		_shiftSoFar = (_shiftSoFar + _shift * (cbSize % _widthInBits)) % _widthInBits;
		if (needsReturn)
		{
			HostServices.Current.ReturnCopyBuffer(byteBuffer);
		}
	}

	protected override byte[] HashFinal()
	{
		checked
		{
			using (ComponentTracer.Create(ComponentId.XorHashing, Log.Level.Verbose, "HashFinal", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\QuickXorHash.cs", 245))
			{
				byte[] array = new byte[unchecked(checked(_widthInBits - 1) / 8) + 1];
				for (int i = 0; i < _data.Length - 1; i++)
				{
					Buffer.BlockCopy(BitConverter.GetBytes(_data[i]), 0, array, i * 8, 8);
				}
				Buffer.BlockCopy(BitConverter.GetBytes(_data[_data.Length - 1]), 0, array, (_data.Length - 1) * 8, array.Length - (_data.Length - 1) * 8);
				if (_includeLength)
				{
					byte[] bytes = BitConverter.GetBytes(_lengthSoFar);
					for (int j = 0; j < bytes.Length; j++)
					{
						ref byte reference = ref array[unchecked(_widthInBits / 8) - bytes.Length + j];
						reference ^= bytes[j];
					}
				}
				return array;
			}
		}
	}

	public sealed override void Initialize()
	{
		checked
		{
			_data = new ulong[unchecked(checked(_widthInBits - 1) / 64) + 1];
			_shiftSoFar = 0;
			_lengthSoFar = 0L;
		}
	}
}
