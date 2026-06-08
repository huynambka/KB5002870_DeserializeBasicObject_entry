using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.GetStreamInfoRequest;

internal class StreamInfoSO : StreamObject
{
	public const uint TypeId = 155u;

	public string StreamPath { get; set; }

	public bool Exists { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public ulong Length { get; set; }

	public Atom CoherencyToken { get; set; }

	public byte[] XorHash { get; set; }

	public override uint TheTypeId => 155u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		StreamPath = StringBinarySerializer.ReadFromBinary(reader);
		Exists = bitReader.ReadBits(1) != 0;
		ReservedMustBeZero = bitReader.ReadBits(7);
		Length = UInt64BinarySerializer.ReadFromBinary(reader);
		CoherencyToken = Atom.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			XorHash = ByteArrayBinarySerializer.ReadFromBinary(reader);
		}
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		StringBinarySerializer.WriteToBinary(writer, StreamPath);
		bitWriter.WriteBits((ulong)(Exists ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
		UInt64BinarySerializer.WriteToBinary(writer, Length);
		Atom.WriteToBinary(writer, CoherencyToken);
		ByteArrayBinarySerializer.WriteToBinary(writer, XorHash);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += StringBinarySerializer.GetBinarySerializedSize(StreamPath);
			num += UInt64BinarySerializer.GetBinarySerializedSize(Length);
			num++;
			num += Atom.GetBinarySerializedSize(CoherencyToken);
			return num + ByteArrayBinarySerializer.GetBinarySerializedSize(XorHash);
		}
	}
}
