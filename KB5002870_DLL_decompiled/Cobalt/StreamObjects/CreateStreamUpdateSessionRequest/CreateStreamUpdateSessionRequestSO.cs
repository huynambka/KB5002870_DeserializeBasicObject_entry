using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.CreateStreamUpdateSessionRequest;

internal class CreateStreamUpdateSessionRequestSO : StreamObject
{
	public const uint TypeId = 57u;

	public ExtendedGuid StreamId { get; set; }

	public ArrayGuid SessionId { get; set; }

	public string Scope { get; set; }

	public Atom CoherencyToken { get; set; }

	public override uint TheTypeId => 57u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		StreamId = ExtendedGuid.ReadFromBinary(reader);
		SessionId = ArrayGuid.ReadFromBinary(reader);
		Scope = StringBinarySerializer.ReadFromBinary(reader);
		CoherencyToken = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ExtendedGuid.WriteToBinary(writer, StreamId);
		ArrayGuid.WriteToBinary(writer, SessionId);
		StringBinarySerializer.WriteToBinary(writer, Scope);
		Atom.WriteToBinary(writer, CoherencyToken);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ExtendedGuid.GetBinarySerializedSize(StreamId);
			num += ArrayGuid.GetBinarySerializedSize(SessionId);
			num += StringBinarySerializer.GetBinarySerializedSize(Scope);
			return num + Atom.GetBinarySerializedSize(CoherencyToken);
		}
	}
}
