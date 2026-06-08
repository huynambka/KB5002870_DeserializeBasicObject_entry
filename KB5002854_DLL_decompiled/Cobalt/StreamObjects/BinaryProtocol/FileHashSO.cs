using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinaryProtocol;

internal class FileHashSO : StreamObject
{
	public const uint TypeId = 142u;

	public ulong Type { get; set; }

	public byte[] Hash { get; set; }

	public override uint TheTypeId => 142u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		Type = UInt64BinarySerializer.ReadFromBinary(reader);
		Hash = ByteArrayBinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		UInt64BinarySerializer.WriteToBinary(writer, Type);
		ByteArrayBinarySerializer.WriteToBinary(writer, Hash);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += UInt64BinarySerializer.GetBinarySerializedSize(Type);
			return num + ByteArrayBinarySerializer.GetBinarySerializedSize(Hash);
		}
	}
}
