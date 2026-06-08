using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.QueryDiagnosticInfoRequest;

internal class QueryDiagnosticStorageInfoResponseSO : StreamObject
{
	public const uint TypeId = 118u;

	public Atom DiagnosticInfo { get; set; }

	public override uint TheTypeId => 118u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		DiagnosticInfo = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		Atom.WriteToBinary(writer, DiagnosticInfo);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + Atom.GetBinarySerializedSize(DiagnosticInfo));
	}
}
