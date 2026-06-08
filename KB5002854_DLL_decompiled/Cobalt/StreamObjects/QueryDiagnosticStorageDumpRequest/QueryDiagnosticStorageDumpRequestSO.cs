using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.QueryDiagnosticStorageDumpRequest;

internal class QueryDiagnosticStorageDumpRequestSO : StreamObject
{
	public const uint TypeId = 114u;

	public ArrayGuid DumpFormat { get; set; }

	public ulong CoherencyId { get; set; }

	public ulong StartPoint { get; set; }

	public ulong Quota { get; set; }

	public override uint TheTypeId => 114u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		DumpFormat = ArrayGuid.ReadFromBinary(reader);
		CoherencyId = UInt64BinarySerializer.ReadFromBinary(reader);
		StartPoint = UInt64BinarySerializer.ReadFromBinary(reader);
		Quota = UInt64BinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ArrayGuid.WriteToBinary(writer, DumpFormat);
		UInt64BinarySerializer.WriteToBinary(writer, CoherencyId);
		UInt64BinarySerializer.WriteToBinary(writer, StartPoint);
		UInt64BinarySerializer.WriteToBinary(writer, Quota);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ArrayGuid.GetBinarySerializedSize(DumpFormat);
			num += UInt64BinarySerializer.GetBinarySerializedSize(CoherencyId);
			num += UInt64BinarySerializer.GetBinarySerializedSize(StartPoint);
			return num + UInt64BinarySerializer.GetBinarySerializedSize(Quota);
		}
	}
}
