using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.QueryTotalDataElementSizeRequest;

internal class QueryTotalDataElementSizeResponseSO : StreamObject
{
	public const uint TypeId = 124u;

	public ulong Size { get; set; }

	public override uint TheTypeId => 124u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		Size = UInt64BinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		UInt64BinarySerializer.WriteToBinary(writer, Size);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + UInt64BinarySerializer.GetBinarySerializedSize(Size));
	}
}
