using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.SetMultipleStreamsDataRequest;

internal class StreamPathDataSO : StreamObject
{
	public const uint TypeId = 151u;

	public string StreamPath { get; set; }

	public Atom Data { get; set; }

	public bool IsDiffGram { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public Atom CoherencyToken { get; set; }

	public override uint TheTypeId => 151u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		StreamPath = StringBinarySerializer.ReadFromBinary(reader);
		Data = Atom.ReadFromBinary(reader);
		IsDiffGram = bitReader.ReadBits(1) != 0;
		ReservedMustBeZero = bitReader.ReadBits(7);
		CoherencyToken = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		StringBinarySerializer.WriteToBinary(writer, StreamPath);
		Atom.WriteToBinary(writer, Data);
		bitWriter.WriteBits((ulong)(IsDiffGram ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
		Atom.WriteToBinary(writer, CoherencyToken);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += StringBinarySerializer.GetBinarySerializedSize(StreamPath);
			num += Atom.GetBinarySerializedSize(Data);
			num += Atom.GetBinarySerializedSize(CoherencyToken);
			return num + 1;
		}
	}
}
