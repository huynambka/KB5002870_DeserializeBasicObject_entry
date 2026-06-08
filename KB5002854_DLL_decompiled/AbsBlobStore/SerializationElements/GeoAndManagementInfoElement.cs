using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("GeoAndManagementInfoElement")]
public class GeoAndManagementInfoElement : SerializationElementBaseX<GeoAndManagementInfoElement>
{
	[SerializationAttribute(0)]
	public string GeoRegion { get; set; }

	[SerializationAttribute(0)]
	public uint ServiceType { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.Position < positionEndOfItems)
		{
			GeoRegion = Primitives.ReadString(reader);
			if (reader.Position < positionEndOfItems)
			{
				ServiceType = Primitives.ReadUInt32(reader);
			}
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteString(writer, GeoRegion);
		Primitives.WriteUInt32(writer, ServiceType);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Primitives.SerializedSizeOfString(GeoRegion);
				return num + Primitives.SerializedSizeOfUInt32(ServiceType);
			}
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
	}
}
