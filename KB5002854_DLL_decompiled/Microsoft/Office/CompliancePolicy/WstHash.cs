using System;

namespace Microsoft.Office.CompliancePolicy;

public sealed class WstHash
{
	private int maxHash;

	public int MaxHash => maxHash;

	public WstHash(int maxHash)
	{
		if (maxHash < 1)
		{
			throw new ArgumentException("maxHash must be > 0");
		}
		this.maxHash = maxHash;
	}

	public static int GetHash(Guid guid, int maxHash)
	{
		if (maxHash < 1)
		{
			throw new ArgumentException("maxHash must be > 0");
		}
		long num = 0L;
		long num2 = 31415L;
		byte[] array = guid.ToByteArray();
		for (int i = 0; i < array.Length; i++)
		{
			num = (num2 * num + array[i]) % 16381;
			num2 = num2 * 27183 % 16380;
		}
		return (int)(num % maxHash);
	}

	public static int GetHash(string strKey, int maxHash)
	{
		if (maxHash < 1)
		{
			throw new ArgumentException("maxHash must be > 0");
		}
		if (strKey == null)
		{
			throw new ArgumentException("GetHash - invalid strkey");
		}
		long num = 0L;
		long num2 = 31415L;
		char[] array = strKey.ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			num = (num2 * num + array[i]) % 16381;
			num2 = num2 * 27183 % 16380;
		}
		return (int)(num % maxHash);
	}

	public static int GetHash(long largeKey, int maxHash)
	{
		if (maxHash < 1)
		{
			throw new ArgumentException("maxHash must be > 0");
		}
		long num = 0L;
		long num2 = 31415L;
		for (int i = 4; i < 8; i++)
		{
			num = (num2 * num + GetByte(largeKey, i)) % 16381;
			num2 = num2 * 27183 % 16380;
		}
		for (int j = 0; j < 4; j++)
		{
			num = (num2 * num + GetByte(largeKey, j)) % 16381;
			num2 = num2 * 27183 % 16380;
		}
		return (int)(num % maxHash);
	}

	public int GetHash(Guid guid)
	{
		return GetHash(guid, maxHash);
	}

	public int GetHash(string strKey)
	{
		return GetHash(strKey, maxHash);
	}

	public int GetHash(long largeKey)
	{
		return GetHash(largeKey, maxHash);
	}

	internal static long GetByte(long ival, int ib)
	{
		return (ival >>> ib * 8) & 0xFF;
	}
}
