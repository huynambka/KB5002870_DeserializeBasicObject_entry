using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("AbsStorageAccountCredElement")]
public class AbsStorageAccountCredElement : SerializationElementBaseX<AbsStorageAccountCredElement>
{
	[SerializationAttribute(0)]
	public string AccountUri { get; set; }

	[SerializationAttribute(0)]
	public string PrimarySAS { get; set; }

	[SerializationAttribute(0)]
	public string SecondarySAS { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.Position >= positionEndOfItems)
		{
			return;
		}
		AccountUri = Primitives.ReadString(reader);
		if (reader.Position < positionEndOfItems)
		{
			PrimarySAS = Primitives.ReadString(reader);
			if (reader.Position < positionEndOfItems)
			{
				SecondarySAS = Primitives.ReadString(reader);
			}
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteString(writer, AccountUri);
		Primitives.WriteString(writer, PrimarySAS);
		Primitives.WriteString(writer, SecondarySAS);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Primitives.SerializedSizeOfString(AccountUri);
				num += Primitives.SerializedSizeOfString(PrimarySAS);
				return num + Primitives.SerializedSizeOfString(SecondarySAS);
			}
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
	}
}
