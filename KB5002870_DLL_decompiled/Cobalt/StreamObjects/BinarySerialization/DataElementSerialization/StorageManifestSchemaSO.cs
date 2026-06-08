using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;

internal class StorageManifestSchemaSO : StreamObject
{
	public const uint TypeId = 12u;

	public ArrayGuid SchemaId { get; set; }

	public override uint TheTypeId => 12u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		SchemaId = ArrayGuid.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ArrayGuid.WriteToBinary(writer, SchemaId);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + ArrayGuid.GetBinarySerializedSize(SchemaId));
	}
}
