using System.Collections.Generic;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;

namespace Cobalt.StreamObjects.EnumerateStreamsRequest;

internal class EnumerateStreamsResponseSO : StreamObject
{
	public const uint TypeId = 145u;

	public List<string> StreamPaths { get; set; }

	public override uint TheTypeId => 145u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		int num = Primitives.ReadInt32Count(reader);
		StreamPaths = new List<string>(num);
		for (int i = 0; i < num; i = checked(i + 1))
		{
			string item = StringBinarySerializer.ReadFromBinary(reader);
			StreamPaths.Add(item);
		}
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		if (StreamPaths != null)
		{
			UInt64BinarySerializer.WriteToBinary(writer, checked((ulong)StreamPaths.Count));
			{
				foreach (string streamPath in StreamPaths)
				{
					StringBinarySerializer.WriteToBinary(writer, streamPath);
				}
				return;
			}
		}
		UInt64BinarySerializer.WriteToBinary(writer, 0uL);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			if (StreamPaths != null)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)StreamPaths.Count);
				foreach (string streamPath in StreamPaths)
				{
					num += StringBinarySerializer.GetBinarySerializedSize(streamPath);
				}
			}
			else
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
			}
			return num;
		}
	}
}
