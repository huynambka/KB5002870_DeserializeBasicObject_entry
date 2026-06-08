using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinaryProtocol;

internal class ResponseDataElementMappingEntrySO : StreamObject
{
	public const uint TypeId = 127u;

	public DataElementId DataElementId { get; set; }

	public SerialNumber SerialNumber { get; set; }

	public ulong HashingSchemeValue { get; set; }

	public Atom Hash { get; set; }

	public override uint TheTypeId => 127u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		DataElementId = DataElementId.ReadFromBinary(reader);
		SerialNumber = SerialNumber.ReadFromBinary(reader);
		HashingSchemeValue = UInt64BinarySerializer.ReadFromBinary(reader);
		Hash = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		DataElementId.WriteToBinary(writer, DataElementId);
		SerialNumber.WriteToBinary(writer, SerialNumber);
		UInt64BinarySerializer.WriteToBinary(writer, HashingSchemeValue);
		Atom.WriteToBinary(writer, Hash);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += DataElementId.GetBinarySerializedSize(DataElementId);
			num += SerialNumber.GetBinarySerializedSize(SerialNumber);
			num += UInt64BinarySerializer.GetBinarySerializedSize(HashingSchemeValue);
			return num + Atom.GetBinarySerializedSize(Hash);
		}
	}
}
