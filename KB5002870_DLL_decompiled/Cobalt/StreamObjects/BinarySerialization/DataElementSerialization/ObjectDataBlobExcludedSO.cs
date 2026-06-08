using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;

internal class ObjectDataBlobExcludedSO : StreamObject
{
	public const uint TypeId = 125u;

	public ulong BinaryDataSize { get; set; }

	public override uint TheTypeId => 125u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BinaryDataSize = UInt64BinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		UInt64BinarySerializer.WriteToBinary(writer, BinaryDataSize);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + UInt64BinarySerializer.GetBinarySerializedSize(BinaryDataSize));
	}
}
