using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;

internal class DataElementHashSO : StreamObject
{
	public const uint TypeId = 6u;

	public ulong HashingSchemeValue { get; set; }

	public Atom HashValue { get; set; }

	public override uint TheTypeId => 6u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		HashingSchemeValue = UInt64BinarySerializer.ReadFromBinary(reader);
		HashValue = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		UInt64BinarySerializer.WriteToBinary(writer, HashingSchemeValue);
		Atom.WriteToBinary(writer, HashValue);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += UInt64BinarySerializer.GetBinarySerializedSize(HashingSchemeValue);
			return num + Atom.GetBinarySerializedSize(HashValue);
		}
	}
}
