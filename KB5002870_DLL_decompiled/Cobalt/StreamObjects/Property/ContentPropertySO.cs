using System;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.Property;

internal class ContentPropertySO : StreamObject
{
	public const uint TypeId = 165u;

	public Guid Namespace { get; set; }

	public string Id { get; set; }

	public DateTime ExpiryTime { get; set; }

	public ulong ContentPropertyRetention { get; set; }

	public bool HasExpiryTime { get; set; }

	public ulong ReservedMustbeZero { get; set; }

	public override uint TheTypeId => 165u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		Namespace = GuidBinarySerializer.ReadFromBinary(reader);
		Id = StringBinarySerializer.ReadFromBinary(reader);
		ExpiryTime = DateTimeBinarySerializer.ReadFromBinary(reader);
		ContentPropertyRetention = UInt64BinarySerializer.ReadFromBinary(reader);
		HasExpiryTime = bitReader.ReadBits(1) != 0;
		ReservedMustbeZero = bitReader.ReadBits(7);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		GuidBinarySerializer.WriteToBinary(writer, Namespace);
		StringBinarySerializer.WriteToBinary(writer, Id);
		DateTimeBinarySerializer.WriteToBinary(writer, ExpiryTime);
		UInt64BinarySerializer.WriteToBinary(writer, ContentPropertyRetention);
		bitWriter.WriteBits((ulong)(HasExpiryTime ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustbeZero, 7);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += GuidBinarySerializer.GetBinarySerializedSize(Namespace);
			num += StringBinarySerializer.GetBinarySerializedSize(Id);
			num += DateTimeBinarySerializer.GetBinarySerializedSize(ExpiryTime);
			num += UInt64BinarySerializer.GetBinarySerializedSize(ContentPropertyRetention);
			return num + 1;
		}
	}
}
