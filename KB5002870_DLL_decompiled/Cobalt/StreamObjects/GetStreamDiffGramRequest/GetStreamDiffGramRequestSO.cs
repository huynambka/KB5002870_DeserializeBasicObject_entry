using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.GetStreamDiffGramRequest;

internal class GetStreamDiffGramRequestSO : StreamObject
{
	public const uint TypeId = 148u;

	public Atom Manifest { get; set; }

	public string StreamPath { get; set; }

	public override uint TheTypeId => 148u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		Manifest = Atom.ReadFromBinary(reader);
		StreamPath = StringBinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		Atom.WriteToBinary(writer, Manifest);
		StringBinarySerializer.WriteToBinary(writer, StreamPath);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += Atom.GetBinarySerializedSize(Manifest);
			return num + StringBinarySerializer.GetBinarySerializedSize(StreamPath);
		}
	}
}
