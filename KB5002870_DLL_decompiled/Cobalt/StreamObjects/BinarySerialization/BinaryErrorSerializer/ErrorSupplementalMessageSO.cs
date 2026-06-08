using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryErrorSerializer;

internal class ErrorSupplementalMessageSO : StreamObject
{
	public const uint TypeId = 78u;

	public string StringError { get; set; }

	public override uint TheTypeId => 78u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		StringError = StringBinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		StringBinarySerializer.WriteToBinary(writer, StringError);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + StringBinarySerializer.GetBinarySerializedSize(StringError));
	}
}
