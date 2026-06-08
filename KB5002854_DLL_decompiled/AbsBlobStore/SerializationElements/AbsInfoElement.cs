using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("AbsInfoElement")]
public class AbsInfoElement : SerializationElementBaseX<AbsInfoElement>
{
	[SerializationAttribute(0)]
	public string ContainerPoolId { get; set; }

	[SerializationAttribute(0)]
	public uint ContainerIndex { get; set; }

	[SerializationAttribute(0)]
	public string SiteKeyId { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.Position >= positionEndOfItems)
		{
			return;
		}
		ContainerPoolId = Primitives.ReadString(reader);
		if (reader.Position < positionEndOfItems)
		{
			ContainerIndex = Primitives.ReadUInt32(reader);
			if (reader.Position < positionEndOfItems)
			{
				SiteKeyId = Primitives.ReadString(reader);
			}
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteString(writer, ContainerPoolId);
		Primitives.WriteUInt32(writer, ContainerIndex);
		Primitives.WriteString(writer, SiteKeyId);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Primitives.SerializedSizeOfString(ContainerPoolId);
				num += Primitives.SerializedSizeOfUInt32(ContainerIndex);
				return num + Primitives.SerializedSizeOfString(SiteKeyId);
			}
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
	}
}
