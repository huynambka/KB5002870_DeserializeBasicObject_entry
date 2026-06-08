using System;

namespace Cobalt;

public sealed class ByteArray
{
	private int _length;

	private byte[] _array = ByteArrayUtils.EmptyByteArray;

	private static readonly int[] CapacityGrowthCurve = new int[14]
	{
		0, 256, 512, 1024, 2048, 4096, 8192, 16384, 32768, 65536,
		131072, 262144, 524288, 1048576
	};

	public int Length
	{
		get
		{
			return _length;
		}
		set
		{
			EnsureCapacity(value);
			_length = value;
		}
	}

	public byte[] Array => _array;

	public byte this[int index]
	{
		get
		{
			if (index >= _length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return _array[index];
		}
		set
		{
			if (index >= _length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			_array[index] = value;
		}
	}

	public ByteArray(int capacity = 0)
	{
		EnsureCapacity(capacity);
	}

	public ByteArray(byte[] array)
	{
		if (array != null)
		{
			_array = array;
			_length = array.Length;
		}
		else
		{
			EnsureCapacity(0);
		}
	}

	public void EnsureCapacity(int requestedCapacity)
	{
		if (requestedCapacity <= _array.Length)
		{
			return;
		}
		if (requestedCapacity > Utils.MaxNonLohAllocationSize)
		{
			throw new ArgumentException("Capacity exceeds non-LOH size");
		}
		int num = 0;
		int[] capacityGrowthCurve = CapacityGrowthCurve;
		foreach (int num2 in capacityGrowthCurve)
		{
			if (requestedCapacity <= num)
			{
				break;
			}
			num = num2;
		}
		num = Math.Min(Utils.MaxNonLohAllocationSize, num);
		if (requestedCapacity > num)
		{
			throw new ArgumentException("Capacity is too large");
		}
		if (num >= _array.Length)
		{
			byte[] array = new byte[num];
			Buffer.BlockCopy(_array, 0, array, 0, _length);
			_array = array;
		}
	}
}
