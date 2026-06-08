using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinaryProtocol.UserAgentSerialization;

internal class UserAgentGuidSO : StreamObject
{
	public const uint TypeId = 85u;

	public ArrayGuid UserAgentGuid { get; set; }

	public override uint TheTypeId => 85u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		UserAgentGuid = ArrayGuid.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ArrayGuid.WriteToBinary(writer, UserAgentGuid);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + ArrayGuid.GetBinarySerializedSize(UserAgentGuid));
	}
}
