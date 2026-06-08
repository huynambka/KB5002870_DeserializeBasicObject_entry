using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryLegacyFilterSerialization;

internal class FilterArgCustomFilterSO : StreamObject
{
	public const uint TypeId = 80u;

	public ArrayGuid CustomFilterId { get; set; }

	public Atom CustomFilterData { get; set; }

	public override uint TheTypeId => 80u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		CustomFilterId = ArrayGuid.ReadFromBinary(reader);
		CustomFilterData = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ArrayGuid.WriteToBinary(writer, CustomFilterId);
		Atom.WriteToBinary(writer, CustomFilterData);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ArrayGuid.GetBinarySerializedSize(CustomFilterId);
			return num + Atom.GetBinarySerializedSize(CustomFilterData);
		}
	}
}
