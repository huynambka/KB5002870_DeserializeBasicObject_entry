using System.IO;
using Cobalt.Base.IO;

namespace Cobalt;

public class Crc64
{
	private static readonly ulong[] Table;

	public static ulong ComputeChecksum(byte[] array, ulong seedCrc = 0uL, int offset = 0, int? count = null)
	{
		seedCrc = ~seedCrc;
		checked
		{
			count = count ?? (array.Length - offset);
			for (int i = offset; i < count; i++)
			{
				byte b = (byte)((seedCrc & 0xFF) ^ array[i]);
				seedCrc = (seedCrc >> 8) ^ Table[b];
			}
			return ~seedCrc;
		}
	}

	public static ulong ComputeChecksum(Stream data, long maxBytesToCompute = long.MaxValue, ulong seedCrc = 0uL, bool ensureCrcMaxBytesToCompute = false)
	{
		long num = maxBytesToCompute;
		checked
		{
			while (num > 0)
			{
				byte[] array = new byte[4096];
				int num2 = data.Read(array, 0, (num >= array.Length) ? array.Length : ((int)num));
				if (num2 == 0)
				{
					break;
				}
				seedCrc = ComputeChecksum(array, seedCrc, 0, num2);
				num -= num2;
			}
			if (ensureCrcMaxBytesToCompute && num > 0)
			{
				throw new EndOfStreamException();
			}
			return seedCrc;
		}
	}

	public static ulong ComputeChecksum(Bytes data, ulong seedCrc = 0uL)
	{
		if (data == null)
		{
			return seedCrc;
		}
		BytesReader bytesReader = new BytesReader(data, ulong.MaxValue);
		while (bytesReader.Next())
		{
			byte[] bytes = bytesReader.GetBytes();
			int count = bytesReader.Count;
			int? count2 = count;
			seedCrc = ComputeChecksum(bytes, seedCrc, 0, count2);
		}
		return seedCrc;
	}

	public static ulong ComputeChecksum(byte value, ulong seedCrc = 0uL)
	{
		ulong num = ~seedCrc;
		byte b = checked((byte)((num & 0xFF) ^ value));
		num = (num >> 8) ^ Table[b];
		return ~num;
	}

	public static ulong ComputeChecksum(uint value, ulong seedCrc = 0uL, bool bigEndian = false)
	{
		ulong num = ~seedCrc;
		checked
		{
			if (bigEndian)
			{
				for (int num2 = 24; num2 >= 0; num2 -= 8)
				{
					byte b = (byte)((value >> num2) & 0xFF);
					byte b2 = (byte)((num & 0xFF) ^ b);
					num = (num >> 8) ^ Table[b2];
				}
			}
			else
			{
				for (int i = 0; i < 32; i += 8)
				{
					byte b3 = (byte)((value >> i) & 0xFF);
					byte b4 = (byte)((num & 0xFF) ^ b3);
					num = (num >> 8) ^ Table[b4];
				}
			}
			return ~num;
		}
	}

	public static ulong ComputeChecksum(int value, ulong seedCrc = 0uL, bool bigEndian = false)
	{
		return ComputeChecksum((uint)value, seedCrc, bigEndian);
	}

	static Crc64()
	{
		Table = new ulong[256];
		checked
		{
			for (int i = 0; i < Table.Length; i++)
			{
				ulong num = (ulong)i;
				for (int j = 0; j < 8; j++)
				{
					num = ((0 == (num & 1)) ? (num >> 1) : ((num >> 1) ^ 0x42F0E1EBA9EA3693L));
				}
				Table[i] = num;
			}
		}
	}
}
