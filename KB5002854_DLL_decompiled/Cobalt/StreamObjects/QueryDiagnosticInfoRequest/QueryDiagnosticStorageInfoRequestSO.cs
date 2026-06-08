using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.QueryDiagnosticInfoRequest;

internal class QueryDiagnosticStorageInfoRequestSO : StreamObject
{
	public const uint TypeId = 117u;

	public ArrayGuid DiagnosticInfoId { get; set; }

	public Atom DiagnosticRequestInfo { get; set; }

	public override uint TheTypeId => 117u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		DiagnosticInfoId = ArrayGuid.ReadFromBinary(reader);
		DiagnosticRequestInfo = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ArrayGuid.WriteToBinary(writer, DiagnosticInfoId);
		Atom.WriteToBinary(writer, DiagnosticRequestInfo);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ArrayGuid.GetBinarySerializedSize(DiagnosticInfoId);
			return num + Atom.GetBinarySerializedSize(DiagnosticRequestInfo);
		}
	}
}
