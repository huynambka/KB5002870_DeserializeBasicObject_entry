namespace AbsBlobStore.SerializationElements;

[SerializationElement("AzureJobsConfigElement")]
public class AzureJobsConfigElement : SerializationElementBaseX<AzureJobsConfigElement>
{
	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
	}
}
