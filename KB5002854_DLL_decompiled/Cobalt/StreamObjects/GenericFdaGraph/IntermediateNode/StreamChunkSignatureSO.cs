using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.GenericFdaGraph.IntermediateNode;

internal class StreamChunkSignatureSO : StreamObject
{
	public const uint TypeId = 33u;

	public byte[] Signature { get; set; }

	public override uint TheTypeId => 33u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		Signature = ByteArrayBinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ByteArrayBinarySerializer.WriteToBinary(writer, Signature);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + ByteArrayBinarySerializer.GetBinarySerializedSize(Signature));
	}
}
