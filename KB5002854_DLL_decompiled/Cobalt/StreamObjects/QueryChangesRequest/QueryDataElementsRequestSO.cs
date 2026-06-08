using System.Collections.Generic;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.QueryChangesRequest;

internal class QueryDataElementsRequestSO : StreamObject
{
	public const uint TypeId = 101u;

	public bool QueryRootedAndExistOnly { get; set; }

	public bool Deep { get; set; }

	public bool StopDeepWhenFilteredOut { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public List<DataElementId> DataElementIds { get; set; }

	public override uint TheTypeId => 101u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		QueryRootedAndExistOnly = bitReader.ReadBits(1) != 0;
		Deep = bitReader.ReadBits(1) != 0;
		StopDeepWhenFilteredOut = bitReader.ReadBits(1) != 0;
		ReservedMustBeZero = bitReader.ReadBits(5);
		int num = Primitives.ReadInt32Count(reader);
		DataElementIds = new List<DataElementId>(num);
		for (int i = 0; i < num; i = checked(i + 1))
		{
			DataElementId item = DataElementId.ReadFromBinary(reader);
			DataElementIds.Add(item);
		}
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		bitWriter.WriteBits((ulong)(QueryRootedAndExistOnly ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(Deep ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(StopDeepWhenFilteredOut ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 5);
		if (DataElementIds != null)
		{
			UInt64BinarySerializer.WriteToBinary(writer, checked((ulong)DataElementIds.Count));
			{
				foreach (DataElementId dataElementId in DataElementIds)
				{
					DataElementId.WriteToBinary(writer, dataElementId);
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
			if (DataElementIds != null)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)DataElementIds.Count);
				foreach (DataElementId dataElementId in DataElementIds)
				{
					num += DataElementId.GetBinarySerializedSize(dataElementId);
				}
			}
			else
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
			}
			return num + 1;
		}
	}
}
