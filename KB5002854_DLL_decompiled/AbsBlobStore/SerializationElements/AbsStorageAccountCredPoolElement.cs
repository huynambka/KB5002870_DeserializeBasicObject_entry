using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("AbsStorageAccountCredPoolElement")]
public class AbsStorageAccountCredPoolElement : SerializationElementBaseX<AbsStorageAccountCredPoolElement>
{
	[SerializationAttribute(0)]
	public string ServiceTypes { get; set; }

	[SerializationAttribute(0)]
	public string Resources { get; set; }

	[SerializationAttribute(0)]
	public string Permissions { get; set; }

	[SerializationAttribute(0)]
	public string Protocols { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.Position >= positionEndOfItems)
		{
			return;
		}
		ServiceTypes = Primitives.ReadString(reader);
		if (reader.Position >= positionEndOfItems)
		{
			return;
		}
		Resources = Primitives.ReadString(reader);
		if (reader.Position < positionEndOfItems)
		{
			Permissions = Primitives.ReadString(reader);
			if (reader.Position < positionEndOfItems)
			{
				Protocols = Primitives.ReadString(reader);
			}
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteString(writer, ServiceTypes);
		Primitives.WriteString(writer, Resources);
		Primitives.WriteString(writer, Permissions);
		Primitives.WriteString(writer, Protocols);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Primitives.SerializedSizeOfString(ServiceTypes);
				num += Primitives.SerializedSizeOfString(Resources);
				num += Primitives.SerializedSizeOfString(Permissions);
				return num + Primitives.SerializedSizeOfString(Protocols);
			}
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
	}
}
