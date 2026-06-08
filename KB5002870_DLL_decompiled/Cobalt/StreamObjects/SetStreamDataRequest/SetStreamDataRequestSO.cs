using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.SetStreamDataRequest;

internal class SetStreamDataRequestSO : StreamObject
{
	public const uint TypeId = 59u;

	public ExtendedGuid StreamId { get; set; }

	public Atom Data { get; set; }

	public string Scope { get; set; }

	public bool IsDiffGram { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public Atom CoherencyToken { get; set; }

	public override uint TheTypeId => 59u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		StreamId = ExtendedGuid.ReadFromBinary(reader);
		Data = Atom.ReadFromBinary(reader);
		Scope = StringBinarySerializer.ReadFromBinary(reader);
		IsDiffGram = bitReader.ReadBits(1) != 0;
		ReservedMustBeZero = bitReader.ReadBits(7);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			CoherencyToken = Atom.ReadFromBinary(reader);
		}
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		ExtendedGuid.WriteToBinary(writer, StreamId);
		Atom.WriteToBinary(writer, Data);
		StringBinarySerializer.WriteToBinary(writer, Scope);
		bitWriter.WriteBits((ulong)(IsDiffGram ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
		Atom.WriteToBinary(writer, CoherencyToken);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ExtendedGuid.GetBinarySerializedSize(StreamId);
			num += Atom.GetBinarySerializedSize(Data);
			num += StringBinarySerializer.GetBinarySerializedSize(Scope);
			num += Atom.GetBinarySerializedSize(CoherencyToken);
			return num + 1;
		}
	}
}
