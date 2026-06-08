namespace AbsBlobStore.SerializationElements;

[SerializationElement("AbsStorageAccountPoolElement")]
public class AbsStorageAccountPoolElement : SerializationElementBaseX<AbsStorageAccountPoolElement>
{
	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
	}
}
