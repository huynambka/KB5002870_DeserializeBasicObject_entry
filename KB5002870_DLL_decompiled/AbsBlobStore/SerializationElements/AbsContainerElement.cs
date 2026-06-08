using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("AbsContainerElement")]
public class AbsContainerElement : SerializationElementBaseX<AbsContainerElement>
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

	[SerializationAttribute(0)]
	public string PrimaryListCred { get; set; }

	[SerializationAttribute(0)]
	public string SecondaryListCred { get; set; }

	[SerializationAttribute(0)]
	public string PrimaryDeleteCred { get; set; }

	[SerializationAttribute(0)]
	public string SecondaryDeleteCred { get; set; }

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
		if (reader.Position >= positionEndOfItems)
		{
			return;
		}
		PrimaryWriteCred = Primitives.ReadString(reader);
		if (reader.Position >= positionEndOfItems)
		{
			return;
		}
		SecondaryWriteCred = Primitives.ReadString(reader);
		if (reader.Position >= positionEndOfItems)
		{
			return;
		}
		PrimaryListCred = Primitives.ReadString(reader);
		if (reader.Position >= positionEndOfItems)
		{
			return;
		}
		SecondaryListCred = Primitives.ReadString(reader);
		if (reader.Position < positionEndOfItems)
		{
			PrimaryDeleteCred = Primitives.ReadString(reader);
			if (reader.Position < positionEndOfItems)
			{
				SecondaryDeleteCred = Primitives.ReadString(reader);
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
		Primitives.WriteString(writer, PrimaryListCred);
		Primitives.WriteString(writer, SecondaryListCred);
		Primitives.WriteString(writer, PrimaryDeleteCred);
		Primitives.WriteString(writer, SecondaryDeleteCred);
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
				num += Primitives.SerializedSizeOfString(SecondaryWriteCred);
				num += Primitives.SerializedSizeOfString(PrimaryListCred);
				num += Primitives.SerializedSizeOfString(SecondaryListCred);
				num += Primitives.SerializedSizeOfString(PrimaryDeleteCred);
				return num + Primitives.SerializedSizeOfString(SecondaryDeleteCred);
			}
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
	}
}
