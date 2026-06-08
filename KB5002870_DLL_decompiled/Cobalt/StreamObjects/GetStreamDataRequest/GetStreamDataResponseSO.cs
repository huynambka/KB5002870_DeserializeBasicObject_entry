using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.GetStreamDataRequest;

internal class GetStreamDataResponseSO : StreamObject
{
	public const uint TypeId = 50u;

	public Atom Data { get; set; }

	public ulong StreamLength { get; set; }

	public Atom CoherencyToken { get; set; }

	public override uint TheTypeId => 50u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		Data = Atom.ReadFromBinary(reader);
		StreamLength = UInt64BinarySerializer.ReadFromBinary(reader);
		CoherencyToken = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		Atom.WriteToBinary(writer, Data);
		UInt64BinarySerializer.WriteToBinary(writer, StreamLength);
		Atom.WriteToBinary(writer, CoherencyToken);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += Atom.GetBinarySerializedSize(Data);
			num += UInt64BinarySerializer.GetBinarySerializedSize(StreamLength);
			return num + Atom.GetBinarySerializedSize(CoherencyToken);
		}
	}
}
