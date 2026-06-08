using System;
using System.Globalization;
using Cobalt.Base.IO;

namespace Cobalt.BinarySerialization;

public class Primitives
{
	public static void WriteInt32(CobaltBinaryWriter writer, int value)
	{
		writer.Write(value);
	}

	public static ulong SerializedSizeOfInt32(int value)
	{
		return 4uL;
	}

	public static int ReadInt32(CobaltBinaryReader reader)
	{
		return reader.ReadInt32();
	}

	public static string WriteInt32ToString(int value)
	{
		return value.ToString(CultureInfo.InvariantCulture);
	}

	public static void WriteInt64(CobaltBinaryWriter writer, long value)
	{
		writer.Write(value);
	}

	public static ulong SerializedSizeOfInt64(long value)
	{
		return 8uL;
	}

	public static long ReadInt64(CobaltBinaryReader reader)
	{
		return reader.ReadInt64();
	}

	public static string WriteInt64ToString(long value)
	{
		return value.ToString(CultureInfo.InvariantCulture);
	}

	public static int ReadInt32Count(CobaltBinaryReader reader, uint maxValue = 2147483647u)
	{
		ulong num = UInt64BinarySerializer.ReadFromBinary(reader);
		if (num > int.MaxValue || num > maxValue)
		{
			throw new ErrorExceptionTag(23621711u, ErrorValue.InvalidSerialization);
		}
		return checked((int)num);
	}

	public static void WriteUInt32Array(CobaltBinaryWriter writer, uint[] array)
	{
		checked
		{
			if (array != null)
			{
				UInt64BinarySerializer.WriteToBinary(writer, (ulong)array.Length);
				byte[] copyBuffer = HostServices.Current.GetCopyBuffer();
				int num = array.Length * 4;
				int num2 = 0;
				while (num2 < num)
				{
					int num3 = Math.Min(num - num2, copyBuffer.Length);
					Buffer.BlockCopy(array, num2, copyBuffer, 0, num3);
					num2 += num3;
					writer.Write(copyBuffer, 0, num3);
				}
				HostServices.Current.ReturnCopyBuffer(copyBuffer);
			}
			else
			{
				UInt64BinarySerializer.WriteToBinary(writer, 0uL);
			}
		}
	}

	public static ulong SerializedSizeOfUInt32Array(uint[] array)
	{
		if (array != null)
		{
			return checked(UInt64BinarySerializer.GetBinarySerializedSize((ulong)array.Length) + (ulong)array.Length * 4);
		}
		return UInt64BinarySerializer.GetBinarySerializedSize(0uL);
	}

	public static uint[] ReadUInt32Array(CobaltBinaryReader reader)
	{
		ulong num = UInt64BinarySerializer.ReadFromBinary(reader);
		uint[] array = new uint[num];
		checked
		{
			if (num != 0)
			{
				byte[] copyBuffer = HostServices.Current.GetCopyBuffer();
				int num2 = array.Length * 4;
				int num3;
				for (int i = 0; i < num2; i += num3)
				{
					num3 = Math.Min(num2 - i, copyBuffer.Length);
					reader.Read(copyBuffer, 0, num3);
					Buffer.BlockCopy(copyBuffer, 0, array, i, num3);
				}
				HostServices.Current.ReturnCopyBuffer(copyBuffer);
			}
			return array;
		}
	}
}
