using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("UnencryptedRecoveredTenantKeyDataElement")]
public class UnencryptedRecoveredTenantKeyDataElement : SerializationElementBaseX<UnencryptedRecoveredTenantKeyDataElement>
{
	[SerializationAttribute(0)]
	public string RecoveryKeyId { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.Position < positionEndOfItems)
		{
			RecoveryKeyId = Primitives.ReadString(reader);
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteString(writer, RecoveryKeyId);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + Primitives.SerializedSizeOfString(RecoveryKeyId));
		}
		throw new ErrorException(ErrorCodes.InvalidSerialization);
	}
}
