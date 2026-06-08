namespace AbsBlobStore.SerializationElements;

[SerializationElement("AbsContainerPoolElement")]
public class AbsContainerPoolElement : SerializationElementBaseX<AbsContainerPoolElement>
{
	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
	}
}
