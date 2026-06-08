using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("ProvisionedResourceCredentialsElement")]
public class ProvisionedResourceCredentialsElement : SerializationElementBaseX<ProvisionedResourceCredentialsElement>
{
	[SerializationAttribute(0)]
	public uint ProvisionedPermissionType { get; set; }

	[SerializationAttribute(0)]
	public string Credential { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.Position < positionEndOfItems)
		{
			ProvisionedPermissionType = Primitives.ReadUInt32(reader);
			if (reader.Position < positionEndOfItems)
			{
				Credential = Primitives.ReadString(reader);
			}
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteUInt32(writer, ProvisionedPermissionType);
		Primitives.WriteString(writer, Credential);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Primitives.SerializedSizeOfUInt32(ProvisionedPermissionType);
				return num + Primitives.SerializedSizeOfString(Credential);
			}
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
	}
}
