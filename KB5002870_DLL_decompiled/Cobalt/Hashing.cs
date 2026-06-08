using System;
using System.Collections.Generic;
using Cobalt.Base.IO;

namespace Cobalt;

public static class Hashing
{
	public static int Hash(int value)
	{
		uint num = (uint)value;
		num = num + 2127912214 + (num << 12);
		num = num ^ 0xC761C23Cu ^ (num >> 19);
		num = num + 374761393 + (num << 5);
		num = (uint)((int)num + -744332180) ^ (num << 9);
		num = (uint)((int)num + -42973499) + (num << 3);
		return (int)(num ^ 0xB55A4F09u ^ (num >> 16));
	}

	public static int Hash(uint value)
	{
		value = value + 2127912214 + (value << 12);
		value = value ^ 0xC761C23Cu ^ (value >> 19);
		value = value + 374761393 + (value << 5);
		value = (uint)((int)value + -744332180) ^ (value << 9);
		value = (uint)((int)value + -42973499) + (value << 3);
		value = value ^ 0xB55A4F09u ^ (value >> 16);
		return (int)value;
	}

	public static int Hash(long value)
	{
		return (int)((value >> 32) ^ (value & 0xFFFFFFFFu));
	}

	public static int Hash(ulong value)
	{
		return (int)((value >> 32) ^ (value & 0xFFFFFFFFu));
	}

	public static int Hash(params int[] values)
	{
		int num = 0;
		foreach (int value in values)
		{
			num ^= Hash(value);
		}
		return num;
	}

	public static int Hash(params uint[] values)
	{
		int num = 0;
		foreach (uint value in values)
		{
			num ^= Hash(value);
		}
		return num;
	}

	public static int Hash(IEnumerable<int> values)
	{
		int num = 0;
		foreach (int value in values)
		{
			num ^= Hash(value);
		}
		return num;
	}

	public static int Hash(IEnumerable<uint> values)
	{
		int num = 0;
		foreach (uint value in values)
		{
			num ^= Hash(value);
		}
		return num;
	}

	public static int Hash(params long[] values)
	{
		int num = 0;
		foreach (long value in values)
		{
			num ^= Hash(value);
		}
		return num;
	}

	public static int Hash(params ulong[] values)
	{
		int num = 0;
		foreach (ulong value in values)
		{
			num ^= Hash(value);
		}
		return num;
	}

	public static int Hash(IEnumerable<long> values)
	{
		int num = 0;
		foreach (long value in values)
		{
			num ^= Hash(value);
		}
		return num;
	}

	public static int Hash(IEnumerable<ulong> values)
	{
		int num = 0;
		foreach (ulong value in values)
		{
			num ^= Hash(value);
		}
		return num;
	}

	public static int Hash(bool value)
	{
		if (!value)
		{
			return 1105313247;
		}
		return 1051558157;
	}

	public static int Hash(Bytes bytes)
	{
		return (int)Crc32.ComputeChecksum(bytes);
	}

	public static int Hash(byte[] array)
	{
		if (array == null)
		{
			return 0;
		}
		return (int)Crc32.ComputeChecksum(array);
	}

	public static int Hash(string text)
	{
		int num = 0;
		using CharEnumerator charEnumerator = text.GetEnumerator();
		while (charEnumerator.MoveNext())
		{
			uint num2 = charEnumerator.Current;
			if (charEnumerator.MoveNext())
			{
				num2 |= (uint)charEnumerator.Current << 16;
			}
			num = CombineHashes(num, Hash(num2));
		}
		return num;
	}

	internal static int CombineHashes(int hash1, int hash2)
	{
		return ((hash1 << 5) + hash1) ^ hash2;
	}

	internal static int CombineHashes(int hash1, int hash2, int hash3)
	{
		return ((hash1 << 5) + hash1) ^ (((hash2 << 5) + hash2) ^ hash3);
	}

	internal static int CombineHashes(int hash1, int hash2, int hash3, int hash4)
	{
		return ((hash1 << 5) + hash1) ^ (((hash2 << 5) + hash2) ^ (((hash3 << 5) + hash3) ^ hash4));
	}

	public static int CombineHashes(IEnumerable<object> objects)
	{
		using IEnumerator<object> enumerator = objects.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return 0;
		}
		int num = ((enumerator.Current != null) ? enumerator.Current.GetHashCode() : 0);
		while (enumerator.MoveNext())
		{
			num ^= ((num << 5) + num) ^ ((enumerator.Current != null) ? enumerator.Current.GetHashCode() : 0);
		}
		return num;
	}

	public static int CombineHashes(params object[] objects)
	{
		if (objects.Length == 0)
		{
			return 0;
		}
		int num = objects[0].GetHashCode();
		for (int i = 1; i < objects.Length; i++)
		{
			num ^= ((num << 5) + num) ^ objects[i].GetHashCode();
		}
		return num;
	}

	public static int CombineHashes(params int[] hashes)
	{
		if (hashes.Length == 0)
		{
			return 0;
		}
		int num = hashes[0];
		for (int i = 1; i < hashes.Length; i++)
		{
			num ^= ((num << 5) + num) ^ hashes[i];
		}
		return num;
	}

	public static int CombineHashes(IEnumerable<int> hashes)
	{
		int num = 0;
		int num2 = 0;
		foreach (int hash in hashes)
		{
			num = ((num2 != 0) ? (num ^ (((num << 5) + num) ^ hash)) : hash);
		}
		return num;
	}

	public static int Hash(IEnumerable<object> objects)
	{
		if (objects == null)
		{
			return 0;
		}
		using IEnumerator<object> enumerator = objects.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return 0;
		}
		int num = enumerator.Current.GetHashCode();
		while (enumerator.MoveNext())
		{
			num = ((num << 5) + num) ^ enumerator.Current.GetHashCode();
		}
		return num;
	}
}
