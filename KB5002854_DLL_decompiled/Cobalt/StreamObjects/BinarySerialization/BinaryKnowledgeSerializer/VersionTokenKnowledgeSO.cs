using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryKnowledgeSerializer;

internal class VersionTokenKnowledgeSO : StreamObject
{
	public const uint TypeId = 140u;

	public Atom TokenData { get; set; }

	public override uint TheTypeId => 140u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		TokenData = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		Atom.WriteToBinary(writer, TokenData);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + Atom.GetBinarySerializedSize(TokenData));
	}
}
