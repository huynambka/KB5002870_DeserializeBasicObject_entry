using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("MigrationDebugQueueElement")]
public class MigrationDebugQueueElement : SerializationElementBaseX<MigrationDebugQueueElement>
{
	[SerializationAttribute(0)]
	public string SasUri { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.Position < positionEndOfItems)
		{
			SasUri = Primitives.ReadString(reader);
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteString(writer, SasUri);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + Primitives.SerializedSizeOfString(SasUri));
		}
		throw new ErrorException(ErrorCodes.InvalidSerialization);
	}
}
