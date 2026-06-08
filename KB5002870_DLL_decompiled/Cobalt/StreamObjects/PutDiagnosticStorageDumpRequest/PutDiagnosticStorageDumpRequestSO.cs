using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.PutDiagnosticStorageDumpRequest;

internal class PutDiagnosticStorageDumpRequestSO : StreamObject
{
	public const uint TypeId = 116u;

	public ArrayGuid DumpFormatId { get; set; }

	public Atom Dump { get; set; }

	public override uint TheTypeId => 116u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		DumpFormatId = ArrayGuid.ReadFromBinary(reader);
		Dump = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ArrayGuid.WriteToBinary(writer, DumpFormatId);
		Atom.WriteToBinary(writer, Dump);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ArrayGuid.GetBinarySerializedSize(DumpFormatId);
			return num + Atom.GetBinarySerializedSize(Dump);
		}
	}
}
