using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("ProvisioningSASContainerInfoElement")]
public class ProvisioningSASContainerInfoElement : SerializationElementBaseX<ProvisioningSASContainerInfoElement>
{
	[SerializationAttribute(0)]
	public uint IsPrimaryPool { get; set; }

	[SerializationAttribute(0)]
	public string SASContainerUri { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.Position < positionEndOfItems)
		{
			IsPrimaryPool = Primitives.ReadUInt32(reader);
			if (reader.Position < positionEndOfItems)
			{
				SASContainerUri = Primitives.ReadString(reader);
			}
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteUInt32(writer, IsPrimaryPool);
		Primitives.WriteString(writer, SASContainerUri);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Primitives.SerializedSizeOfUInt32(IsPrimaryPool);
				return num + Primitives.SerializedSizeOfString(SASContainerUri);
			}
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
	}
}
