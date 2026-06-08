using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.GenericFdaGraph.IntermediateNode;

internal class StreamChunkLeafDataHashSO : StreamObject
{
	public const uint TypeId = 47u;

	public byte[] Hash { get; set; }

	public override uint TheTypeId => 47u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		Hash = ByteArrayBinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ByteArrayBinarySerializer.WriteToBinary(writer, Hash);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + ByteArrayBinarySerializer.GetBinarySerializedSize(Hash));
	}
}
