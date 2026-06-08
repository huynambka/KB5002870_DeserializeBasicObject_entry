using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryErrorSerializer;

internal class ErrorSupplementalFilenameSO : StreamObject
{
	public const uint TypeId = 100u;

	public string Filename { get; set; }

	public string Data { get; set; }

	public override uint TheTypeId => 100u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		Filename = StringBinarySerializer.ReadFromBinary(reader);
		Data = StringBinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		StringBinarySerializer.WriteToBinary(writer, Filename);
		StringBinarySerializer.WriteToBinary(writer, Data);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += StringBinarySerializer.GetBinarySerializedSize(Filename);
			return num + StringBinarySerializer.GetBinarySerializedSize(Data);
		}
	}
}
