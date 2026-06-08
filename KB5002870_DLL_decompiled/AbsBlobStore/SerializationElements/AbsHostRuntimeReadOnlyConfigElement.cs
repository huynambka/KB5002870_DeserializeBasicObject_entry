namespace AbsBlobStore.SerializationElements;

[SerializationElement("AbsHostRuntimeReadOnlyConfigElement")]
public class AbsHostRuntimeReadOnlyConfigElement : SerializationElementBaseX<AbsHostRuntimeReadOnlyConfigElement>
{
	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
	}
}
