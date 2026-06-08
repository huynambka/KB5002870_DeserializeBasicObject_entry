using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("MigrationConfigElement")]
public class MigrationConfigElement : SerializationElementBaseX<MigrationConfigElement>
{
	[SerializationAttribute(0)]
	public uint ContainerSASBlobsToUsePerDay { get; set; }

	[SerializationAttribute(0)]
	public uint QueueSASBlobsToUsePerDay { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.Position < positionEndOfItems)
		{
			ContainerSASBlobsToUsePerDay = Primitives.ReadUInt32(reader);
			if (reader.Position < positionEndOfItems)
			{
				QueueSASBlobsToUsePerDay = Primitives.ReadUInt32(reader);
			}
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteUInt32(writer, ContainerSASBlobsToUsePerDay);
		Primitives.WriteUInt32(writer, QueueSASBlobsToUsePerDay);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Primitives.SerializedSizeOfUInt32(ContainerSASBlobsToUsePerDay);
				return num + Primitives.SerializedSizeOfUInt32(QueueSASBlobsToUsePerDay);
			}
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
	}
}
