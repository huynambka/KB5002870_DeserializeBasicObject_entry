using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryKnowledgeSerializer;

internal class OpaqueKnowledgeEntrySO : StreamObject
{
	public const uint TypeId = 46u;

	public ExtendedGuid Key { get; set; }

	public Atom Value { get; set; }

	public override uint TheTypeId => 46u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		Key = ExtendedGuid.ReadFromBinary(reader);
		Value = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ExtendedGuid.WriteToBinary(writer, Key);
		Atom.WriteToBinary(writer, Value);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ExtendedGuid.GetBinarySerializedSize(Key);
			return num + Atom.GetBinarySerializedSize(Value);
		}
	}
}
