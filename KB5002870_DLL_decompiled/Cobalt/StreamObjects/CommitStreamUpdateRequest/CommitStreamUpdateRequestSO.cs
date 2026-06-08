using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.CommitStreamUpdateRequest;

internal class CommitStreamUpdateRequestSO : StreamObject
{
	public const uint TypeId = 53u;

	public ExtendedGuid StreamId { get; set; }

	public ArrayGuid SessionId { get; set; }

	public ulong ExpectedLength { get; set; }

	public bool UseExpectedLength { get; set; }

	public bool IsDiffGram { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public string Scope { get; set; }

	public Atom CoherencyToken { get; set; }

	public override uint TheTypeId => 53u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		StreamId = ExtendedGuid.ReadFromBinary(reader);
		SessionId = ArrayGuid.ReadFromBinary(reader);
		ExpectedLength = UInt64BinarySerializer.ReadFromBinary(reader);
		UseExpectedLength = bitReader.ReadBits(1) != 0;
		IsDiffGram = bitReader.ReadBits(1) != 0;
		ReservedMustBeZero = bitReader.ReadBits(6);
		Scope = StringBinarySerializer.ReadFromBinary(reader);
		CoherencyToken = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		ExtendedGuid.WriteToBinary(writer, StreamId);
		ArrayGuid.WriteToBinary(writer, SessionId);
		UInt64BinarySerializer.WriteToBinary(writer, ExpectedLength);
		bitWriter.WriteBits((ulong)(UseExpectedLength ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(IsDiffGram ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 6);
		StringBinarySerializer.WriteToBinary(writer, Scope);
		Atom.WriteToBinary(writer, CoherencyToken);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ExtendedGuid.GetBinarySerializedSize(StreamId);
			num += ArrayGuid.GetBinarySerializedSize(SessionId);
			num += UInt64BinarySerializer.GetBinarySerializedSize(ExpectedLength);
			num += StringBinarySerializer.GetBinarySerializedSize(Scope);
			num++;
			return num + Atom.GetBinarySerializedSize(CoherencyToken);
		}
	}
}
