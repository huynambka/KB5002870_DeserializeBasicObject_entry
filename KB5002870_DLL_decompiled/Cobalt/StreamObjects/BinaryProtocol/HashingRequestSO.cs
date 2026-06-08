using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.BinaryProtocol;

internal class HashingRequestSO : StreamObject
{
	public const uint TypeId = 136u;

	public ulong HashingSchemeValue { get; set; }

	public bool ReturnUploadedDataElementSerialNumbers { get; set; }

	public bool ReturnUploadedDataElementHashes { get; set; }

	public bool RequestHashesInsteadOfData { get; set; }

	public bool ReturnDataElementHashes { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public override uint TheTypeId => 136u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		HashingSchemeValue = UInt64BinarySerializer.ReadFromBinary(reader);
		ReturnUploadedDataElementSerialNumbers = bitReader.ReadBits(1) != 0;
		ReturnUploadedDataElementHashes = bitReader.ReadBits(1) != 0;
		RequestHashesInsteadOfData = bitReader.ReadBits(1) != 0;
		ReturnDataElementHashes = bitReader.ReadBits(1) != 0;
		ReservedMustBeZero = bitReader.ReadBits(4);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		UInt64BinarySerializer.WriteToBinary(writer, HashingSchemeValue);
		bitWriter.WriteBits((ulong)(ReturnUploadedDataElementSerialNumbers ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(ReturnUploadedDataElementHashes ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(RequestHashesInsteadOfData ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(ReturnDataElementHashes ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 4);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += UInt64BinarySerializer.GetBinarySerializedSize(HashingSchemeValue);
			return num + 1;
		}
	}
}
