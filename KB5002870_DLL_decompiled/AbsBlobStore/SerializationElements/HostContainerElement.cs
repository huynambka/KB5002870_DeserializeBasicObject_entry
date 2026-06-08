using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("HostContainerElement")]
public class HostContainerElement : SerializationElementBaseX<HostContainerElement>
{
	[SerializationAttribute(0)]
	public string Uri { get; set; }

	[SerializationAttribute(0)]
	public string PrimaryReadCred { get; set; }

	[SerializationAttribute(0)]
	public string SecondaryReadCred { get; set; }

	[SerializationAttribute(0)]
	public string PrimaryWriteCred { get; set; }

	[SerializationAttribute(0)]
	public string SecondaryWriteCred { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.Position >= positionEndOfItems)
		{
			return;
		}
		Uri = Primitives.ReadString(reader);
		if (reader.Position >= positionEndOfItems)
		{
			return;
		}
		PrimaryReadCred = Primitives.ReadString(reader);
		if (reader.Position >= positionEndOfItems)
		{
			return;
		}
		SecondaryReadCred = Primitives.ReadString(reader);
		if (reader.Position < positionEndOfItems)
		{
			PrimaryWriteCred = Primitives.ReadString(reader);
			if (reader.Position < positionEndOfItems)
			{
				SecondaryWriteCred = Primitives.ReadString(reader);
			}
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteString(writer, Uri);
		Primitives.WriteString(writer, PrimaryReadCred);
		Primitives.WriteString(writer, SecondaryReadCred);
		Primitives.WriteString(writer, PrimaryWriteCred);
		Primitives.WriteString(writer, SecondaryWriteCred);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Primitives.SerializedSizeOfString(Uri);
				num += Primitives.SerializedSizeOfString(PrimaryReadCred);
				num += Primitives.SerializedSizeOfString(SecondaryReadCred);
				num += Primitives.SerializedSizeOfString(PrimaryWriteCred);
				return num + Primitives.SerializedSizeOfString(SecondaryWriteCred);
			}
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
	}
}
