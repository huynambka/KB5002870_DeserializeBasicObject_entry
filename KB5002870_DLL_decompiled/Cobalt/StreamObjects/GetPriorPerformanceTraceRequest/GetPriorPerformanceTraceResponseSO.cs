using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.GetPriorPerformanceTraceRequest;

internal class GetPriorPerformanceTraceResponseSO : StreamObject
{
	public const uint TypeId = 159u;

	public Atom PerformanceTraceAtom { get; set; }

	public override uint TheTypeId => 159u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		PerformanceTraceAtom = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		Atom.WriteToBinary(writer, PerformanceTraceAtom);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + Atom.GetBinarySerializedSize(PerformanceTraceAtom));
	}
}
