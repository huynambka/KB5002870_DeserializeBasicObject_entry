using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("BlobCapacityMetricsElement")]
public class BlobCapacityMetricsElement : SerializationElementBaseX<BlobCapacityMetricsElement>
{
	[SerializationAttribute(0)]
	public string Host { get; set; }

	[SerializationAttribute(0)]
	public ulong Capacity { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.Position < positionEndOfItems)
		{
			Host = Primitives.ReadString(reader);
			if (reader.Position < positionEndOfItems)
			{
				Capacity = Primitives.ReadUInt(reader);
			}
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteString(writer, Host);
		Primitives.WriteUInt(writer, Capacity);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Primitives.SerializedSizeOfString(Host);
				return num + Primitives.SerializedSizeOfUInt(Capacity);
			}
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
	}
}
