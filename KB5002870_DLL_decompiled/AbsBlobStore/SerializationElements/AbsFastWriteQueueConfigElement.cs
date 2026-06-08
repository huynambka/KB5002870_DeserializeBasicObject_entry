using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("AbsFastWriteQueueConfigElement")]
public class AbsFastWriteQueueConfigElement : SerializationElementBaseX<AbsFastWriteQueueConfigElement>
{
	[SerializationAttribute(0)]
	public uint MaxQueueSize { get; set; }

	[SerializationAttribute(0)]
	public uint QueueQueryIntervalInSeconds { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.Position < positionEndOfItems)
		{
			MaxQueueSize = Primitives.ReadUInt32(reader);
			if (reader.Position < positionEndOfItems)
			{
				QueueQueryIntervalInSeconds = Primitives.ReadUInt32(reader);
			}
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteUInt32(writer, MaxQueueSize);
		Primitives.WriteUInt32(writer, QueueQueryIntervalInSeconds);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Primitives.SerializedSizeOfUInt32(MaxQueueSize);
				return num + Primitives.SerializedSizeOfUInt32(QueueQueryIntervalInSeconds);
			}
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
	}
}
