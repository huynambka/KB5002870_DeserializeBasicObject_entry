using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryLegacyFilterSerialization;

internal class FilterArgIndexEntryKeyTypeSO : StreamObject
{
	public const uint TypeId = 143u;

	public ulong KeyType { get; set; }

	public override uint TheTypeId => 143u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		KeyType = UInt64BinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		UInt64BinarySerializer.WriteToBinary(writer, KeyType);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + UInt64BinarySerializer.GetBinarySerializedSize(KeyType));
	}
}
