using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("AzureJobsProviderElement")]
public class AzureJobsProviderElement : SerializationElementBaseX<AzureJobsProviderElement>
{
	[SerializationAttribute(0)]
	public string QueueUri { get; set; }

	[SerializationAttribute(0)]
	public string ContainerUri { get; set; }

	[SerializationAttribute(0)]
	public string PoisonQueueUri { get; set; }

	[SerializationAttribute(0)]
	public string PoisonContainerUri { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.Position >= positionEndOfItems)
		{
			return;
		}
		QueueUri = Primitives.ReadString(reader);
		if (reader.Position >= positionEndOfItems)
		{
			return;
		}
		ContainerUri = Primitives.ReadString(reader);
		if (reader.Position < positionEndOfItems)
		{
			PoisonQueueUri = Primitives.ReadString(reader);
			if (reader.Position < positionEndOfItems)
			{
				PoisonContainerUri = Primitives.ReadString(reader);
			}
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteString(writer, QueueUri);
		Primitives.WriteString(writer, ContainerUri);
		Primitives.WriteString(writer, PoisonQueueUri);
		Primitives.WriteString(writer, PoisonContainerUri);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Primitives.SerializedSizeOfString(QueueUri);
				num += Primitives.SerializedSizeOfString(ContainerUri);
				num += Primitives.SerializedSizeOfString(PoisonQueueUri);
				return num + Primitives.SerializedSizeOfString(PoisonContainerUri);
			}
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
	}
}
