using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinaryProtocol;

internal class TransferredExtendedGuidRangeSO : StreamObject
{
	public const uint TypeId = 130u;

	public ArrayGuid GuidUsed { get; set; }

	public Range RangeNotToUse { get; set; }

	public override uint TheTypeId => 130u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		GuidUsed = ArrayGuid.ReadFromBinary(reader);
		RangeNotToUse = Range.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ArrayGuid.WriteToBinary(writer, GuidUsed);
		Range.WriteToBinary(writer, RangeNotToUse);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ArrayGuid.GetBinarySerializedSize(GuidUsed);
			return num + Range.GetBinarySerializedSize(RangeNotToUse);
		}
	}
}
