using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinaryProtocol;

internal class ExtendedGuidRangeReservationUsageSO : StreamObject
{
	public const uint TypeId = 132u;

	public ArrayGuid GuidUsed { get; set; }

	public Range RangeUsed { get; set; }

	public override uint TheTypeId => 132u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		GuidUsed = ArrayGuid.ReadFromBinary(reader);
		RangeUsed = Range.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ArrayGuid.WriteToBinary(writer, GuidUsed);
		Range.WriteToBinary(writer, RangeUsed);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ArrayGuid.GetBinarySerializedSize(GuidUsed);
			return num + Range.GetBinarySerializedSize(RangeUsed);
		}
	}
}
