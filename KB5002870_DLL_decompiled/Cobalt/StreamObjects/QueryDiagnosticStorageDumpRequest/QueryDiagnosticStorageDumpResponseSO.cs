using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.QueryDiagnosticStorageDumpRequest;

internal class QueryDiagnosticStorageDumpResponseSO : StreamObject
{
	public const uint TypeId = 115u;

	public Atom Dump { get; set; }

	public ulong CoherencyId { get; set; }

	public ulong NextStartPoint { get; set; }

	public bool IsPartialResult { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public override uint TheTypeId => 115u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		Dump = Atom.ReadFromBinary(reader);
		CoherencyId = UInt64BinarySerializer.ReadFromBinary(reader);
		NextStartPoint = UInt64BinarySerializer.ReadFromBinary(reader);
		IsPartialResult = bitReader.ReadBits(1) != 0;
		ReservedMustBeZero = bitReader.ReadBits(7);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		Atom.WriteToBinary(writer, Dump);
		UInt64BinarySerializer.WriteToBinary(writer, CoherencyId);
		UInt64BinarySerializer.WriteToBinary(writer, NextStartPoint);
		bitWriter.WriteBits((ulong)(IsPartialResult ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += Atom.GetBinarySerializedSize(Dump);
			num += UInt64BinarySerializer.GetBinarySerializedSize(CoherencyId);
			num += UInt64BinarySerializer.GetBinarySerializedSize(NextStartPoint);
			return num + 1;
		}
	}
}
