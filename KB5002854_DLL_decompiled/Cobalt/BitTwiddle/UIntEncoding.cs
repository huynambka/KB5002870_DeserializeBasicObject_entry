using System;

namespace Cobalt.BitTwiddle;

public class UIntEncoding
{
	public static uint GetUInt32FromBigEndianBytes(byte[] bytes, int startIndex)
	{
		uint num = BitConverter.ToUInt32(bytes, startIndex);
		if (BitConverter.IsLittleEndian)
		{
			num = ReverseBytes(num);
		}
		return num;
	}

	public static int GetInt32FromBigEndianBytes(byte[] bytes, int startIndex)
	{
		int num = BitConverter.ToInt32(bytes, startIndex);
		if (BitConverter.IsLittleEndian)
		{
			num = ReverseBytes(num);
		}
		return num;
	}

	public static ulong GetUInt64FromBigEndianBytes(byte[] bytes, int startIndex)
	{
		ulong num = BitConverter.ToUInt64(bytes, startIndex);
		if (BitConverter.IsLittleEndian)
		{
			num = ReverseBytes(num);
		}
		return num;
	}

	public static long GetInt64FromBigEndianBytes(byte[] bytes, int startIndex)
	{
		long num = BitConverter.ToInt64(bytes, startIndex);
		if (BitConverter.IsLittleEndian)
		{
			num = ReverseBytes(num);
		}
		return num;
	}

	public static void GetBigEndianBytes(byte[] bytes, int index, uint value)
	{
		checked
		{
			bytes[index++] = (byte)((value & 0xFF000000u) >> 24);
			bytes[index++] = (byte)((value & 0xFF0000) >> 16);
			bytes[index++] = (byte)((value & 0xFF00) >> 8);
			bytes[index] = (byte)(value & 0xFF);
		}
	}

	public static byte[] GetBigEndianBytes(uint value)
	{
		byte[] array = new byte[4];
		GetBigEndianBytes(array, 0, value);
		return array;
	}

	public static void GetBigEndianBytes(byte[] bytes, int index, int value)
	{
		GetBigEndianBytes(bytes, index, (uint)value);
	}

	public static byte[] GetBigEndianBytes(int value)
	{
		byte[] array = new byte[4];
		GetBigEndianBytes(array, 0, value);
		return array;
	}

	public static void GetBigEndianBytes(byte[] bytes, int index, ulong value)
	{
		checked
		{
			bytes[index++] = (byte)((value & 0xFF00000000000000uL) >> 56);
			bytes[index++] = (byte)((value & 0xFF000000000000L) >> 48);
			bytes[index++] = (byte)((value & 0xFF0000000000L) >> 40);
			bytes[index++] = (byte)((value & 0xFF00000000L) >> 32);
			bytes[index++] = (byte)((value & 0xFF000000u) >> 24);
			bytes[index++] = (byte)((value & 0xFF0000) >> 16);
			bytes[index++] = (byte)((value & 0xFF00) >> 8);
			bytes[index] = (byte)(value & 0xFF);
		}
	}

	public static byte[] GetBigEndianBytes(ulong value)
	{
		byte[] array = new byte[8];
		GetBigEndianBytes(array, 0, value);
		return array;
	}

	public static void GetBigEndianBytes(byte[] bytes, int index, long value)
	{
		GetBigEndianBytes(bytes, index, (ulong)value);
	}

	public static byte[] GetBigEndianBytes(long value)
	{
		byte[] array = new byte[8];
		GetBigEndianBytes(array, 0, value);
		return array;
	}

	public static uint GetUInt32FromLittleEndianBytes(byte[] bytes, int startIndex)
	{
		uint num = BitConverter.ToUInt32(bytes, startIndex);
		if (!BitConverter.IsLittleEndian)
		{
			num = ReverseBytes(num);
		}
		return num;
	}

	public static void GetLittleEndianBytes(byte[] bytes, int index, uint value)
	{
		checked
		{
			bytes[index++] = (byte)(value & 0xFF);
			bytes[index++] = (byte)((value & 0xFF00) >> 8);
			bytes[index++] = (byte)((value & 0xFF0000) >> 16);
			bytes[index] = (byte)((value & 0xFF000000u) >> 24);
		}
	}

	public static byte[] GetLittleEndianBytes(uint value)
	{
		byte[] array = new byte[4];
		GetLittleEndianBytes(array, 0, value);
		return array;
	}

	private static uint ReverseBytes(uint value)
	{
		return ((value & 0xFF) << 24) | ((value & 0xFF00) << 8) | ((value & 0xFF0000) >> 8) | ((value & 0xFF000000u) >> 24);
	}

	private static int ReverseBytes(int value)
	{
		return (int)ReverseBytes((uint)value);
	}

	private static ulong ReverseBytes(ulong value)
	{
		return ((value & 0xFF) << 56) | ((value & 0xFF00) << 40) | ((value & 0xFF0000) << 24) | ((value & 0xFF000000u) << 8) | ((value & 0xFF00000000L) >> 8) | ((value & 0xFF0000000000L) >> 24) | ((value & 0xFF000000000000L) >> 40) | ((value & 0xFF00000000000000uL) >> 56);
	}

	private static long ReverseBytes(long value)
	{
		return (long)ReverseBytes((ulong)value);
	}
}
