using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinaryProtocol.UserAgentSerialization;

internal class UserAgentClientAndPlatformSO : StreamObject
{
	public const uint TypeId = 139u;

	public byte[] ClientId { get; set; }

	public byte[] PlatformId { get; set; }

	public override uint TheTypeId => 139u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		ClientId = ByteArrayBinarySerializer.ReadFromBinary(reader);
		PlatformId = ByteArrayBinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ByteArrayBinarySerializer.WriteToBinary(writer, ClientId);
		ByteArrayBinarySerializer.WriteToBinary(writer, PlatformId);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ByteArrayBinarySerializer.GetBinarySerializedSize(ClientId);
			return num + ByteArrayBinarySerializer.GetBinarySerializedSize(PlatformId);
		}
	}
}
