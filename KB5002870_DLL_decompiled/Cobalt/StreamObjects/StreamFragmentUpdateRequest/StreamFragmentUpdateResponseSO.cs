using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.StreamFragmentUpdateRequest;

internal class StreamFragmentUpdateResponseSO : StreamObject
{
	public const uint TypeId = 52u;

	public ulong StreamLengthSoFar { get; set; }

	public override uint TheTypeId => 52u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		StreamLengthSoFar = UInt64BinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		UInt64BinarySerializer.WriteToBinary(writer, StreamLengthSoFar);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + UInt64BinarySerializer.GetBinarySerializedSize(StreamLengthSoFar));
	}
}
