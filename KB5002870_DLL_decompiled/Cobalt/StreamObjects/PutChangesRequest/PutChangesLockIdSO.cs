using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.PutChangesRequest;

internal class PutChangesLockIdSO : StreamObject
{
	public const uint TypeId = 133u;

	public ArrayGuid LockIdGuid { get; set; }

	public LockId LockId { get; set; }

	public override uint TheTypeId => 133u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		LockIdGuid = ArrayGuid.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			LockId = LockId.ReadFromBinary(reader);
		}
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ArrayGuid.WriteToBinary(writer, LockIdGuid);
		LockId.WriteToBinary(writer, LockId);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ArrayGuid.GetBinarySerializedSize(LockIdGuid);
			return num + LockId.GetBinarySerializedSize(LockId);
		}
	}
}
