using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("TenantKeyInfoForRecoveryElement")]
public class TenantKeyInfoForRecoveryElement : SerializationElementBaseX<TenantKeyInfoForRecoveryElement>
{
	[SerializationAttribute(0)]
	public string CustomerKeyPrimaryUri { get; set; }

	[SerializationAttribute(0)]
	public string CustomerKeySecondaryUri { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.Position < positionEndOfItems)
		{
			CustomerKeyPrimaryUri = Primitives.ReadString(reader);
			if (reader.Position < positionEndOfItems)
			{
				CustomerKeySecondaryUri = Primitives.ReadString(reader);
			}
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteString(writer, CustomerKeyPrimaryUri);
		Primitives.WriteString(writer, CustomerKeySecondaryUri);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Primitives.SerializedSizeOfString(CustomerKeyPrimaryUri);
				return num + Primitives.SerializedSizeOfString(CustomerKeySecondaryUri);
			}
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
	}
}
