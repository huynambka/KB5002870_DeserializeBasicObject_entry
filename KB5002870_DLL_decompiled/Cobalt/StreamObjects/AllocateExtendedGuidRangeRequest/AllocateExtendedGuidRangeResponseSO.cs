using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.AllocateExtendedGuidRangeRequest;

internal class AllocateExtendedGuidRangeResponseSO : StreamObject
{
	public const uint TypeId = 129u;

	public ArrayGuid GuidComponent { get; set; }

	public Range IntegerRange { get; set; }

	public override uint TheTypeId => 129u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		GuidComponent = ArrayGuid.ReadFromBinary(reader);
		IntegerRange = Range.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ArrayGuid.WriteToBinary(writer, GuidComponent);
		Range.WriteToBinary(writer, IntegerRange);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ArrayGuid.GetBinarySerializedSize(GuidComponent);
			return num + Range.GetBinarySerializedSize(IntegerRange);
		}
	}
}
