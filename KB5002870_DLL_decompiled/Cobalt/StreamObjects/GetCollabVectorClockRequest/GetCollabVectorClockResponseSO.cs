using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.GetCollabVectorClockRequest;

internal class GetCollabVectorClockResponseSO : StreamObject
{
	public const uint TypeId = 161u;

	public Atom CollabVectorClockAtom { get; set; }

	public override uint TheTypeId => 161u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		CollabVectorClockAtom = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		Atom.WriteToBinary(writer, CollabVectorClockAtom);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + Atom.GetBinarySerializedSize(CollabVectorClockAtom));
	}
}
