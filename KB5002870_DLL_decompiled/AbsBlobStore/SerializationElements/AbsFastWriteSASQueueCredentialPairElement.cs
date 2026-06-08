using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("AbsFastWriteSASQueueCredentialPairElement")]
public class AbsFastWriteSASQueueCredentialPairElement : SerializationElementBaseX<AbsFastWriteSASQueueCredentialPairElement>
{
	[SerializationAttribute(0)]
	public string Primary { get; set; }

	[SerializationAttribute(0)]
	public string Secondary { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.Position < positionEndOfItems)
		{
			Primary = Primitives.ReadString(reader);
			if (reader.Position < positionEndOfItems)
			{
				Secondary = Primitives.ReadString(reader);
			}
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteString(writer, Primary);
		Primitives.WriteString(writer, Secondary);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Primitives.SerializedSizeOfString(Primary);
				return num + Primitives.SerializedSizeOfString(Secondary);
			}
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
	}
}
