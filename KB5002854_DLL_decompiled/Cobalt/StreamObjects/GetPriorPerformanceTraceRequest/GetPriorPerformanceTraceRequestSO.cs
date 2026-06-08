using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.GetPriorPerformanceTraceRequest;

internal class GetPriorPerformanceTraceRequestSO : StreamObject
{
	public const uint TypeId = 158u;

	public Atom Key { get; set; }

	public override uint TheTypeId => 158u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		Key = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		Atom.WriteToBinary(writer, Key);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + Atom.GetBinarySerializedSize(Key));
	}
}
