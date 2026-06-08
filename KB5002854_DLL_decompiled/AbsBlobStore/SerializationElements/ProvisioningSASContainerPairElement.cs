namespace AbsBlobStore.SerializationElements;

[SerializationElement("ProvisioningSASContainerPairElement")]
public class ProvisioningSASContainerPairElement : SerializationElementBaseX<ProvisioningSASContainerPairElement>
{
	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
	}
}
