using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;

internal class DataElementFragmentSO : StreamObject
{
	public const uint TypeId = 106u;

	public DataElementId FragmentOfDataElementId { get; set; }

	public ulong DataElementSize { get; set; }

	public Range FragmentRange { get; set; }

	public Atom FragmentData { get; set; }

	public override uint TheTypeId => 106u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		FragmentOfDataElementId = DataElementId.ReadFromBinary(reader);
		DataElementSize = UInt64BinarySerializer.ReadFromBinary(reader);
		FragmentRange = Range.ReadFromBinary(reader);
		FragmentData = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		DataElementId.WriteToBinary(writer, FragmentOfDataElementId);
		UInt64BinarySerializer.WriteToBinary(writer, DataElementSize);
		Range.WriteToBinary(writer, FragmentRange);
		Atom.WriteToBinary(writer, FragmentData);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += DataElementId.GetBinarySerializedSize(FragmentOfDataElementId);
			num += UInt64BinarySerializer.GetBinarySerializedSize(DataElementSize);
			num += Range.GetBinarySerializedSize(FragmentRange);
			return num + Atom.GetBinarySerializedSize(FragmentData);
		}
	}
}
