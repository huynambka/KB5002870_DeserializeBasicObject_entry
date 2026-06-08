using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinaryProtocol;

internal class SubRequestSO : StreamObject
{
	public const uint TypeId = 66u;

	public ulong RequestId { get; set; }

	public ulong RequestType { get; set; }

	public ulong RequestPriority { get; set; }

	public override uint TheTypeId => 66u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		RequestId = UInt64BinarySerializer.ReadFromBinary(reader);
		RequestType = UInt64BinarySerializer.ReadFromBinary(reader);
		RequestPriority = UInt64BinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		UInt64BinarySerializer.WriteToBinary(writer, RequestId);
		UInt64BinarySerializer.WriteToBinary(writer, RequestType);
		UInt64BinarySerializer.WriteToBinary(writer, RequestPriority);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += UInt64BinarySerializer.GetBinarySerializedSize(RequestId);
			num += UInt64BinarySerializer.GetBinarySerializedSize(RequestType);
			return num + UInt64BinarySerializer.GetBinarySerializedSize(RequestPriority);
		}
	}
}
