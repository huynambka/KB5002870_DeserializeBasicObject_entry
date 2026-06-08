using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryErrorSerializer;

internal class ErrorSO : StreamObject
{
	public const uint TypeId = 77u;

	public ArrayGuid ErrorType { get; set; }

	public override uint TheTypeId => 77u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		ErrorType = ArrayGuid.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ArrayGuid.WriteToBinary(writer, ErrorType);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + ArrayGuid.GetBinarySerializedSize(ErrorType));
	}
}
