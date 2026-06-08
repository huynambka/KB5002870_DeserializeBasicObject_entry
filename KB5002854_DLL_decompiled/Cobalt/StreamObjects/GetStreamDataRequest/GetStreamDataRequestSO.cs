using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.GetStreamDataRequest;

internal class GetStreamDataRequestSO : StreamObject
{
	public const uint TypeId = 49u;

	public Atom CoherencyToken { get; set; }

	public Range StreamRange { get; set; }

	public ExtendedGuid StreamId { get; set; }

	public string Scope { get; set; }

	public override uint TheTypeId => 49u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		CoherencyToken = Atom.ReadFromBinary(reader);
		StreamRange = Range.ReadFromBinary(reader);
		StreamId = ExtendedGuid.ReadFromBinary(reader);
		Scope = StringBinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		Atom.WriteToBinary(writer, CoherencyToken);
		Range.WriteToBinary(writer, StreamRange);
		ExtendedGuid.WriteToBinary(writer, StreamId);
		StringBinarySerializer.WriteToBinary(writer, Scope);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += Atom.GetBinarySerializedSize(CoherencyToken);
			num += Range.GetBinarySerializedSize(StreamRange);
			num += ExtendedGuid.GetBinarySerializedSize(StreamId);
			return num + StringBinarySerializer.GetBinarySerializedSize(Scope);
		}
	}
}
