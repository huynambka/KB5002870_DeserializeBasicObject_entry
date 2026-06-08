using System.Collections.Generic;

namespace Cobalt;

public class ByteArrayComparer : IEqualityComparer<byte[]>
{
	public static readonly ByteArrayComparer Instance = new ByteArrayComparer();

	private ByteArrayComparer()
	{
	}

	public bool Equals(byte[] x, byte[] y)
	{
		if (x == y)
		{
			return true;
		}
		if (x == null || y == null)
		{
			return false;
		}
		if (x.Length != y.Length)
		{
			return false;
		}
		for (int i = 0; i < x.Length; i = checked(i + 1))
		{
			if (x[i] != y[i])
			{
				return false;
			}
		}
		return true;
	}

	public int GetHashCode(byte[] obj)
	{
		int num = 0;
		if (obj != null)
		{
			for (int i = 0; i < obj.Length; i = checked(i + 1))
			{
				num ^= obj[i];
			}
		}
		return num;
	}
}
