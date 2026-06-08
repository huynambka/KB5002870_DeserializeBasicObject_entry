namespace AbsBlobStore.SerializationElements;

[SerializationElement("SiteKeyInfoElement")]
public class SiteKeyInfoElement : SerializationElementBaseX<SiteKeyInfoElement>
{
	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
	}
}
