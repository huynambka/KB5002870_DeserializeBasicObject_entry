using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("AzureJobsMessageProviderSettingsElement")]
public class AzureJobsMessageProviderSettingsElement : SerializationElementBaseX<AzureJobsMessageProviderSettingsElement>
{
	[SerializationAttribute(0)]
	public uint UseCompressionForSending { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.Position < positionEndOfItems)
		{
			UseCompressionForSending = Primitives.ReadUInt32(reader);
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteUInt32(writer, UseCompressionForSending);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + Primitives.SerializedSizeOfUInt32(UseCompressionForSending));
		}
		throw new ErrorException(ErrorCodes.InvalidSerialization);
	}
}
