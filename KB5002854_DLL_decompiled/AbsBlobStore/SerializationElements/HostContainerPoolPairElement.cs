namespace AbsBlobStore.SerializationElements;

[SerializationElement("HostContainerPoolPairElement")]
public class HostContainerPoolPairElement : SerializationElementBaseX<HostContainerPoolPairElement>
{
	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
	}
}
