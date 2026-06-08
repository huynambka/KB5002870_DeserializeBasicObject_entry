using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.GetStreamUpdateStatusRequest;

internal class GetStreamUpdateStatusRequestSO : StreamObject
{
	public const uint TypeId = 61u;

	public ExtendedGuid StreamId { get; set; }

	public ArrayGuid SessionId { get; set; }

	public string Scope { get; set; }

	public override uint TheTypeId => 61u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		StreamId = ExtendedGuid.ReadFromBinary(reader);
		SessionId = ArrayGuid.ReadFromBinary(reader);
		Scope = StringBinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ExtendedGuid.WriteToBinary(writer, StreamId);
		ArrayGuid.WriteToBinary(writer, SessionId);
		StringBinarySerializer.WriteToBinary(writer, Scope);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ExtendedGuid.GetBinarySerializedSize(StreamId);
			num += ArrayGuid.GetBinarySerializedSize(SessionId);
			return num + StringBinarySerializer.GetBinarySerializedSize(Scope);
		}
	}
}
