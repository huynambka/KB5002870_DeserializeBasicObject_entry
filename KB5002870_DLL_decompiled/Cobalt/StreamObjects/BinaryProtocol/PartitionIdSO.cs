using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinaryProtocol;

internal class PartitionIdSO : StreamObject
{
	public const uint TypeId = 131u;

	public ArrayGuid PartitionId { get; set; }

	public override uint TheTypeId => 131u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		PartitionId = ArrayGuid.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ArrayGuid.WriteToBinary(writer, PartitionId);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + ArrayGuid.GetBinarySerializedSize(PartitionId));
	}
}
