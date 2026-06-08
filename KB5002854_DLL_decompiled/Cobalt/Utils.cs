using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;

namespace Cobalt;

public static class Utils
{
	public enum ValueMergeBehavior
	{
		MustBeEqual,
		UseGreater,
		UseLesser
	}

	private static readonly RandomNumberGenerator RandomNumberGenerator = RandomNumberGenerator.Create();

	public static int MaxNonLohAllocationSize => 84000;

	public static T MergeValues<T>(T a, T b, T nullValue = default(T), bool treatNullValueAsNotSet = true, ValueMergeBehavior valueMergeBehavior = ValueMergeBehavior.MustBeEqual)
	{
		if (a == null || EqualityComparer<T>.Default.Equals(a, nullValue))
		{
			return b;
		}
		if (b == null || EqualityComparer<T>.Default.Equals(b, nullValue))
		{
			return a;
		}
		int num = Comparer<T>.Default.Compare(a, b);
		if (num == 0)
		{
			return a;
		}
		switch (valueMergeBehavior)
		{
		case ValueMergeBehavior.UseGreater:
			if (num > 0)
			{
				return a;
			}
			break;
		case ValueMergeBehavior.UseLesser:
			if (num < 0)
			{
				return b;
			}
			break;
		}
		throw new InvalidOperationException("Unable to merge values");
	}

	public static void Swap<T>(ref T a, ref T b)
	{
		T val = a;
		a = b;
		b = val;
	}

	public static void Swap<T>(IList<T> list, int i, int j)
	{
		T value = list[i];
		list[i] = list[j];
		list[j] = value;
	}

	public static bool Implies(bool a, bool b)
	{
		if (a)
		{
			return b;
		}
		return true;
	}

	public static ulong SubtractMinZero(ulong a, ulong b)
	{
		if (a > b)
		{
			return checked(a - b);
		}
		return 0uL;
	}

	public static int Min(ulong a, int b)
	{
		checked
		{
			if (b > 0 && a <= (ulong)b)
			{
				return (int)a;
			}
			return b;
		}
	}

	public static int Min(int a, long b)
	{
		if (b < int.MinValue)
		{
			throw new OverflowException();
		}
		if (a < b)
		{
			return a;
		}
		return checked((int)b);
	}

	public static T[] Array<T>(params T[] args) where T : class
	{
		if (args.All((T x) => x != null))
		{
			return args;
		}
		return args.WhereNotNull().ToArray();
	}

	public static bool EqualsGuid(this string text, ArrayGuid guid)
	{
		if (!ArrayGuid.TryParse(text, out var result))
		{
			return false;
		}
		return result == guid;
	}

	public static byte[] CryptoRandom(int length)
	{
		byte[] array = new byte[length];
		RandomNumberGenerator.GetNonZeroBytes(array);
		return array;
	}

	public static IEnumerable<Range> GetRangeBlocksForFileLength(ulong blockSize, ulong length)
	{
		ulong pos = 0uL;
		for (ulong blocks = length / blockSize; blocks != 0; blocks = checked(blocks - 1))
		{
			yield return Range.CreateFromFirstAndSize(pos, blockSize);
			pos = checked(pos + blockSize);
		}
		ulong lastBlock = length % blockSize;
		if (lastBlock != 0)
		{
			yield return Range.CreateFromFirstAndSize(pos, lastBlock);
		}
	}

	public static uint BoolToUint(bool f)
	{
		return checked((uint)(f ? 1 : 0));
	}

	public static bool UintToBool(uint f)
	{
		return f != 0;
	}

	public static int DivideUp(int dividend, int divisor)
	{
		return checked(dividend + divisor - 1) / divisor;
	}

	public static ulong MaxValueForBitCount(int bitCount)
	{
		if (bitCount == 64)
		{
			return ulong.MaxValue;
		}
		checked
		{
			return unchecked((ulong)(1L << bitCount)) - 1uL;
		}
	}

	public static bool ContainsSameElements<T>(IEnumerable<T> collection1, IEnumerable<T> collection2)
	{
		HashSet<T> hashSet1 = new HashSet<T>(collection1);
		HashSet<T> hashSet2 = new HashSet<T>(collection2);
		if (hashSet1.Any((T t) => !hashSet2.Contains(t)))
		{
			return false;
		}
		if (hashSet2.Any((T t) => !hashSet1.Contains(t)))
		{
			return false;
		}
		return true;
	}

	public static void DumpBytesToXml(Bytes bytes, XmlWriter xmlWriter, int dumpBytesPerLine)
	{
		CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(bytes);
		while (cobaltBinaryReader.LogicalPosition < bytes.Length)
		{
			StringBuilder stringBuilder = new StringBuilder();
			byte[] array = cobaltBinaryReader.ReadBytes(dumpBytesPerLine);
			byte[] array2 = array;
			foreach (byte b in array2)
			{
				stringBuilder.AppendFormat(" {0:X2}", b);
			}
			if (array.Length < dumpBytesPerLine)
			{
				stringBuilder.Append(" ..");
			}
			stringBuilder.Append("  |  ");
			byte[] array3 = array;
			foreach (byte b2 in array3)
			{
				stringBuilder.Append((char)((b2 < 32) ? 46 : b2));
			}
			xmlWriter.WriteStartElement("Binary");
			xmlWriter.WriteValue(stringBuilder.ToString());
			xmlWriter.WriteEndElement();
		}
	}

	public static void WriteFill(BinaryWriter writer, byte b, ulong count)
	{
		checked
		{
			int num = Math.Min(4096, (int)count);
			byte[] buffer = ((b == 0) ? new byte[num] : Enumerable.Repeat(b, num).ToArray());
			ulong num2 = count;
			while (num2 != 0)
			{
				int num3 = Math.Min((int)num2, num);
				writer.Write(buffer, 0, num3);
				num2 -= (ulong)num3;
			}
		}
	}
}
