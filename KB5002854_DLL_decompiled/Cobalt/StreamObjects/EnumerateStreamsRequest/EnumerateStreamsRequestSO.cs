using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.EnumerateStreamsRequest;

internal class EnumerateStreamsRequestSO : StreamObject
{
	public const uint TypeId = 144u;

	public string Scope { get; set; }

	public override uint TheTypeId => 144u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		Scope = StringBinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		StringBinarySerializer.WriteToBinary(writer, Scope);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + StringBinarySerializer.GetBinarySerializedSize(Scope));
	}
}
