using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.StreamFragmentUpdateRequest;

internal class StreamFragmentUpdateRequestSO : StreamObject
{
	public const uint TypeId = 51u;

	public ExtendedGuid StreamId { get; set; }

	public ArrayGuid SessionId { get; set; }

	public Range StreamRange { get; set; }

	public Atom Data { get; set; }

	public ulong ExpectedFinalLength { get; set; }

	public bool UseExpectedFinalLength { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public string Scope { get; set; }

	public bool IsDiffGram { get; set; }

	public ulong ReservedMustBeZero2 { get; set; }

	public Atom CoherencyToken { get; set; }

	public override uint TheTypeId => 51u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		StreamId = ExtendedGuid.ReadFromBinary(reader);
		SessionId = ArrayGuid.ReadFromBinary(reader);
		StreamRange = Range.ReadFromBinary(reader);
		Data = Atom.ReadFromBinary(reader);
		ExpectedFinalLength = UInt64BinarySerializer.ReadFromBinary(reader);
		UseExpectedFinalLength = bitReader.ReadBits(1) != 0;
		ReservedMustBeZero = bitReader.ReadBits(7);
		Scope = StringBinarySerializer.ReadFromBinary(reader);
		IsDiffGram = bitReader.ReadBits(1) != 0;
		ReservedMustBeZero2 = bitReader.ReadBits(7);
		CoherencyToken = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		ExtendedGuid.WriteToBinary(writer, StreamId);
		ArrayGuid.WriteToBinary(writer, SessionId);
		Range.WriteToBinary(writer, StreamRange);
		Atom.WriteToBinary(writer, Data);
		UInt64BinarySerializer.WriteToBinary(writer, ExpectedFinalLength);
		bitWriter.WriteBits((ulong)(UseExpectedFinalLength ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
		StringBinarySerializer.WriteToBinary(writer, Scope);
		bitWriter.WriteBits((ulong)(IsDiffGram ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero2, 7);
		Atom.WriteToBinary(writer, CoherencyToken);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ExtendedGuid.GetBinarySerializedSize(StreamId);
			num += ArrayGuid.GetBinarySerializedSize(SessionId);
			num += Range.GetBinarySerializedSize(StreamRange);
			num += Atom.GetBinarySerializedSize(Data);
			num += UInt64BinarySerializer.GetBinarySerializedSize(ExpectedFinalLength);
			num += StringBinarySerializer.GetBinarySerializedSize(Scope);
			num++;
			num += Atom.GetBinarySerializedSize(CoherencyToken);
			return num + 1;
		}
	}
}
