using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.QueryChangesRequest;

internal class QueryChangesDataConstraintsSO : StreamObject
{
	public const uint TypeId = 89u;

	public ulong DataElementQuota { get; set; }

	public override uint TheTypeId => 89u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		DataElementQuota = UInt64BinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		UInt64BinarySerializer.WriteToBinary(writer, DataElementQuota);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + UInt64BinarySerializer.GetBinarySerializedSize(DataElementQuota));
	}
}
