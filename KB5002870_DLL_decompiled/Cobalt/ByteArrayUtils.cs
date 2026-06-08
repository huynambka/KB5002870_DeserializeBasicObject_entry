using System;

namespace Cobalt;

public static class ByteArrayUtils
{
	public static readonly byte[] EmptyByteArray = new byte[0];

	public static byte[] SubsetCopy(byte[] source, int offset, int count)
	{
		byte[] array = new byte[count];
		Buffer.BlockCopy(source, offset, array, 0, count);
		return array;
	}

	public unsafe static bool AreEqualBytes(byte[] array1, int offset1, byte[] array2, int offset2, int count)
	{
		checked
		{
			if (array1.Length - offset1 < count)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (array2.Length - offset2 < count)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (array1 == array2 && offset1 == offset2)
			{
				return true;
			}
			fixed (byte* ptr = array1)
			{
				fixed (byte* ptr2 = array2)
				{
					int num;
					unchecked
					{
						num = count % 128;
						long* ptr3 = (long*)checked(unchecked((nuint)ptr) + unchecked((nuint)offset1));
						long* ptr4 = (long*)checked(unchecked((nuint)ptr2) + unchecked((nuint)offset2));
						long* ptr5 = (long*)checked(unchecked((nuint)ptr) + unchecked((nuint)offset1) + unchecked((nuint)count) - unchecked((nuint)num));
						while (ptr3 < ptr5)
						{
							if (*ptr3 != *ptr4 || *(long*)checked(unchecked((nuint)ptr3) + (nuint)8u) != *(long*)checked(unchecked((nuint)ptr4) + (nuint)8u) || *(long*)checked(unchecked((nuint)ptr3) + (nuint)16u) != *(long*)checked(unchecked((nuint)ptr4) + (nuint)16u) || *(long*)checked(unchecked((nuint)ptr3) + (nuint)24u) != *(long*)checked(unchecked((nuint)ptr4) + (nuint)24u) || *(long*)checked(unchecked((nuint)ptr3) + (nuint)32u) != *(long*)checked(unchecked((nuint)ptr4) + (nuint)32u) || *(long*)checked(unchecked((nuint)ptr3) + (nuint)40u) != *(long*)checked(unchecked((nuint)ptr4) + (nuint)40u) || *(long*)checked(unchecked((nuint)ptr3) + (nuint)48u) != *(long*)checked(unchecked((nuint)ptr4) + (nuint)48u) || *(long*)checked(unchecked((nuint)ptr3) + (nuint)56u) != *(long*)checked(unchecked((nuint)ptr4) + (nuint)56u) || *(long*)checked(unchecked((nuint)ptr3) + (nuint)64u) != *(long*)checked(unchecked((nuint)ptr4) + (nuint)64u) || *(long*)checked(unchecked((nuint)ptr3) + (nuint)72u) != *(long*)checked(unchecked((nuint)ptr4) + (nuint)72u) || *(long*)checked(unchecked((nuint)ptr3) + (nuint)80u) != *(long*)checked(unchecked((nuint)ptr4) + (nuint)80u) || *(long*)checked(unchecked((nuint)ptr3) + (nuint)88u) != *(long*)checked(unchecked((nuint)ptr4) + (nuint)88u) || *(long*)checked(unchecked((nuint)ptr3) + (nuint)96u) != *(long*)checked(unchecked((nuint)ptr4) + (nuint)96u) || *(long*)checked(unchecked((nuint)ptr3) + (nuint)104u) != *(long*)checked(unchecked((nuint)ptr4) + (nuint)104u) || *(long*)checked(unchecked((nuint)ptr3) + (nuint)112u) != *(long*)checked(unchecked((nuint)ptr4) + (nuint)112u) || *(long*)checked(unchecked((nuint)ptr3) + (nuint)120u) != *(long*)checked(unchecked((nuint)ptr4) + (nuint)120u))
							{
								return false;
							}
							ptr3 = (long*)checked(unchecked((nuint)ptr3) + (nuint)128u);
							ptr4 = (long*)checked(unchecked((nuint)ptr4) + (nuint)128u);
						}
					}
					for (int i = 0; i < num; i++)
					{
						if (array1[offset1 + (count - 1 - i)] != array2[offset2 + (count - 1 - i)])
						{
							return false;
						}
					}
					return true;
				}
			}
		}
	}

	public static bool AreEqualBytes(byte[] array1, byte[] array2)
	{
		if (array1 == array2)
		{
			return true;
		}
		if (array1.Length != array2.Length)
		{
			return false;
		}
		return AreEqualBytes(array1, 0, array2, 0, array1.Length);
	}

	public static int CompareTo(byte[] x, byte[] y)
	{
		if (object.ReferenceEquals(x, y))
		{
			return 0;
		}
		int num = ((x != null) ? x.Length : 0);
		int num2 = ((y != null) ? y.Length : 0);
		if (num > num2)
		{
			return 1;
		}
		if (num < num2)
		{
			return -1;
		}
		for (int i = 0; i < num; i = checked(i + 1))
		{
			if (x[i] > y[i])
			{
				return 1;
			}
			if (x[i] < y[i])
			{
				return -1;
			}
		}
		return 0;
	}

	public static int CompareToWithLitteEndianUInt32Case(byte[] x, byte[] y)
	{
		if (object.ReferenceEquals(x, y))
		{
			return 0;
		}
		int num = ((x != null) ? x.Length : 0);
		int num2 = ((y != null) ? y.Length : 0);
		if (num > num2)
		{
			return 1;
		}
		if (num < num2)
		{
			return -1;
		}
		checked
		{
			for (int i = 0; i < num - 4; i++)
			{
				if (x[i] > y[i])
				{
					return 1;
				}
				if (x[i] < y[i])
				{
					return -1;
				}
			}
			for (int num3 = num - 1; num3 >= num - 4; num3--)
			{
				if (x[num3] > y[num3])
				{
					return 1;
				}
				if (x[num3] < y[num3])
				{
					return -1;
				}
			}
			return 0;
		}
	}
}
