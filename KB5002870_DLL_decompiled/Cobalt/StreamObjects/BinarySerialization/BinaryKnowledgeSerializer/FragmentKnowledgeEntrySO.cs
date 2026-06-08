using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryKnowledgeSerializer;

internal class FragmentKnowledgeEntrySO : StreamObject
{
	public const uint TypeId = 108u;

	public DataElementId DataElementIdFragmentOf { get; set; }

	public ulong DataElementSize { get; set; }

	public Range FragmentRange { get; set; }

	public override uint TheTypeId => 108u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		DataElementIdFragmentOf = DataElementId.ReadFromBinary(reader);
		DataElementSize = UInt64BinarySerializer.ReadFromBinary(reader);
		FragmentRange = Range.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		DataElementId.WriteToBinary(writer, DataElementIdFragmentOf);
		UInt64BinarySerializer.WriteToBinary(writer, DataElementSize);
		Range.WriteToBinary(writer, FragmentRange);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += DataElementId.GetBinarySerializedSize(DataElementIdFragmentOf);
			num += UInt64BinarySerializer.GetBinarySerializedSize(DataElementSize);
			return num + Range.GetBinarySerializedSize(FragmentRange);
		}
	}
}
