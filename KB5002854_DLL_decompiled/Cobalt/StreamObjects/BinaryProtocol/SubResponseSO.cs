using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.BinaryProtocol;

internal class SubResponseSO : StreamObject
{
	public const uint TypeId = 65u;

	public ulong RequestId { get; set; }

	public ulong RequestType { get; set; }

	public bool RequestFailed { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public override uint TheTypeId => 65u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		RequestId = UInt64BinarySerializer.ReadFromBinary(reader);
		RequestType = UInt64BinarySerializer.ReadFromBinary(reader);
		RequestFailed = bitReader.ReadBits(1) != 0;
		ReservedMustBeZero = bitReader.ReadBits(7);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		UInt64BinarySerializer.WriteToBinary(writer, RequestId);
		UInt64BinarySerializer.WriteToBinary(writer, RequestType);
		bitWriter.WriteBits((ulong)(RequestFailed ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += UInt64BinarySerializer.GetBinarySerializedSize(RequestId);
			num += UInt64BinarySerializer.GetBinarySerializedSize(RequestType);
			return num + 1;
		}
	}
}
