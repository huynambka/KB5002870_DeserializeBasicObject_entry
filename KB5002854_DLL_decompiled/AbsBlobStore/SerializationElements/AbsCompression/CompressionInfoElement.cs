using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements.AbsCompression;

[SerializationElement("CompressionInfoElement")]
public class CompressionInfoElement : SerializationElementBaseX<CompressionInfoElement>
{
	[SerializationAttribute(0)]
	public uint Type { get; set; }

	[SerializationAttribute(0)]
	public uint Level { get; set; }

	[SerializationAttribute(0)]
	public string CompressorVersion { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.Position >= positionEndOfItems)
		{
			return;
		}
		Type = Primitives.ReadUInt32(reader);
		if (reader.Position < positionEndOfItems)
		{
			Level = Primitives.ReadUInt32(reader);
			if (reader.Position < positionEndOfItems)
			{
				CompressorVersion = Primitives.ReadString(reader);
			}
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteUInt32(writer, Type);
		Primitives.WriteUInt32(writer, Level);
		Primitives.WriteString(writer, CompressorVersion);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Primitives.SerializedSizeOfUInt32(Type);
				num += Primitives.SerializedSizeOfUInt32(Level);
				return num + Primitives.SerializedSizeOfString(CompressorVersion);
			}
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
	}
}
