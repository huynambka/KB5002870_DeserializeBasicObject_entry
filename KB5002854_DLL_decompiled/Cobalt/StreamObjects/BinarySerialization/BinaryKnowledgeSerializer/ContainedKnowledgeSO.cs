using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryKnowledgeSerializer;

internal class ContainedKnowledgeSO : StreamObject
{
	public const uint TypeId = 68u;

	public ArrayGuid ContainedKnowledgeType { get; set; }

	public override uint TheTypeId => 68u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		ContainedKnowledgeType = ArrayGuid.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ArrayGuid.WriteToBinary(writer, ContainedKnowledgeType);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + ArrayGuid.GetBinarySerializedSize(ContainedKnowledgeType));
	}
}
