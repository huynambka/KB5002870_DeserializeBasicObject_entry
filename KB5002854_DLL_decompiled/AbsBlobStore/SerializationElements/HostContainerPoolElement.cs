using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("HostContainerPoolElement")]
public class HostContainerPoolElement : SerializationElementBaseX<HostContainerPoolElement>
{
	[SerializationAttribute(0)]
	public uint IsPrimaryPool { get; set; }

	[SerializationAttribute(0)]
	public string GeoRegion { get; set; }

	[SerializationAttribute(0)]
	public uint ServiceType { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.Position >= positionEndOfItems)
		{
			return;
		}
		IsPrimaryPool = Primitives.ReadUInt32(reader);
		if (reader.Position < positionEndOfItems)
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
		Primitives.WriteUInt32(writer, IsPrimaryPool);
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
				num += Primitives.SerializedSizeOfUInt32(IsPrimaryPool);
				num += Primitives.SerializedSizeOfString(GeoRegion);
				return num + Primitives.SerializedSizeOfUInt32(ServiceType);
			}
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
	}
}
