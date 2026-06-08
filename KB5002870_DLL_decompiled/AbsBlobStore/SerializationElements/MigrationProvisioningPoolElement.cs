using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("MigrationProvisioningPoolElement")]
public class MigrationProvisioningPoolElement : SerializationElementBaseX<MigrationProvisioningPoolElement>
{
	[SerializationAttribute(0)]
	public string Id { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.Position < positionEndOfItems)
		{
			Id = Primitives.ReadString(reader);
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteString(writer, Id);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + Primitives.SerializedSizeOfString(Id));
		}
		throw new ErrorException(ErrorCodes.InvalidSerialization);
	}
}
