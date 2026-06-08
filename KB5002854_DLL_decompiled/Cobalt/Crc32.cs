using System.IO;
using Cobalt.Base.IO;

namespace Cobalt;

public static class Crc32
{
	private static readonly uint[] Table;

	public static uint ComputeChecksum(byte[] array, uint seedCrc = 0u, int offset = 0, int? count = null)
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

	public static uint ComputeChecksum(Stream data, long maxBytesToCompute = long.MaxValue, uint seedCrc = 0u)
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
			return seedCrc;
		}
	}

	public static uint ComputeChecksum(Bytes data, uint seedCrc = 0u)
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
			int offset = count;
			seedCrc = ComputeChecksum(bytes, seedCrc, offset);
		}
		return seedCrc;
	}

	public static uint ComputeChecksum(byte value, uint seedCrc = 0u)
	{
		uint num = ~seedCrc;
		byte b = checked((byte)((num & 0xFF) ^ value));
		num = (num >> 8) ^ Table[b];
		return ~num;
	}

	public static uint ComputeChecksum(uint value, uint seedCrc = 0u, bool bigEndian = false)
	{
		uint num = ~seedCrc;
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

	public static uint ComputeChecksum(int value, uint seedCrc = 0u, bool bigEndian = false)
	{
		return ComputeChecksum((uint)value, seedCrc, bigEndian);
	}

	static Crc32()
	{
		Table = new uint[256];
		checked
		{
			for (int i = 0; i < Table.Length; i++)
			{
				uint num = (uint)i;
				for (int j = 0; j < 8; j++)
				{
					num = (((num & 1) != 1) ? (num >> 1) : ((num >> 1) ^ 0xEDB88320u));
				}
				Table[i] = num;
			}
		}
	}
}
