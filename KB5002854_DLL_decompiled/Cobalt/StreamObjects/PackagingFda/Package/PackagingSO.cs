using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.PackagingFda.Package;

internal class PackagingSO : StreamObject
{
	public const uint TypeId = 122u;

	public DataElementId StorageIndexId { get; set; }

	public ArrayGuid CellSchemaId { get; set; }

	public override uint TheTypeId => 122u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		StorageIndexId = DataElementId.ReadFromBinary(reader);
		CellSchemaId = ArrayGuid.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		DataElementId.WriteToBinary(writer, StorageIndexId);
		ArrayGuid.WriteToBinary(writer, CellSchemaId);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += DataElementId.GetBinarySerializedSize(StorageIndexId);
			return num + ArrayGuid.GetBinarySerializedSize(CellSchemaId);
		}
	}
}
