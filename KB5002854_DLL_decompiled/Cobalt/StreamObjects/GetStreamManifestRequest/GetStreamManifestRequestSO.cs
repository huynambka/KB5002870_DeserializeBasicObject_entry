using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.GetStreamManifestRequest;

internal class GetStreamManifestRequestSO : StreamObject
{
	public const uint TypeId = 146u;

	public uint AnalysisType { get; set; }

	public string StreamPath { get; set; }

	public Atom CoherencyToken { get; set; }

	public override uint TheTypeId => 146u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		AnalysisType = UInt32BinarySerializer.ReadFromBinary(reader);
		StreamPath = StringBinarySerializer.ReadFromBinary(reader);
		CoherencyToken = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		UInt32BinarySerializer.WriteToBinary(writer, AnalysisType);
		StringBinarySerializer.WriteToBinary(writer, StreamPath);
		Atom.WriteToBinary(writer, CoherencyToken);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += UInt32BinarySerializer.GetBinarySerializedSize(AnalysisType);
			num += StringBinarySerializer.GetBinarySerializedSize(StreamPath);
			return num + Atom.GetBinarySerializedSize(CoherencyToken);
		}
	}
}
