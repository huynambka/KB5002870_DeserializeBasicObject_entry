using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("AbsConfigBlobLocatorElement")]
public class AbsConfigBlobLocatorElement : SerializationElementBaseX<AbsConfigBlobLocatorElement>
{
	[SerializationAttribute(0)]
	public string AbsId { get; set; }

	[SerializationAttribute(0)]
	public byte[] AbsInfo { get; set; }

	[SerializationAttribute(0)]
	public string Partition { get; set; }

	[SerializationAttribute(0)]
	public string Type { get; set; }

	[SerializationAttribute(0)]
	public string PrimaryReadUri { get; set; }

	[SerializationAttribute(0)]
	public string DRReadUri { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.Position >= positionEndOfItems)
		{
			return;
		}
		AbsId = Primitives.ReadString(reader);
		if (reader.Position >= positionEndOfItems)
		{
			return;
		}
		int num = Primitives.ReadInt32(reader);
		AbsInfo = new byte[num];
		for (int i = 0; i < num; i = checked(i + 1))
		{
			AbsInfo[i] = Primitives.ReadByte(reader);
		}
		if (reader.Position >= positionEndOfItems)
		{
			return;
		}
		Partition = Primitives.ReadString(reader);
		if (reader.Position >= positionEndOfItems)
		{
			return;
		}
		Type = Primitives.ReadString(reader);
		if (reader.Position < positionEndOfItems)
		{
			PrimaryReadUri = Primitives.ReadString(reader);
			if (reader.Position < positionEndOfItems)
			{
				DRReadUri = Primitives.ReadString(reader);
			}
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteString(writer, AbsId);
		if (AbsInfo != null)
		{
			Primitives.WriteUInt(writer, checked((ulong)AbsInfo.Length));
			byte[] absInfo = AbsInfo;
			foreach (byte value in absInfo)
			{
				Primitives.WriteByte(writer, value);
			}
		}
		else
		{
			Primitives.WriteUInt(writer, 0uL);
		}
		Primitives.WriteString(writer, Partition);
		Primitives.WriteString(writer, Type);
		Primitives.WriteString(writer, PrimaryReadUri);
		Primitives.WriteString(writer, DRReadUri);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Primitives.SerializedSizeOfString(AbsId);
				if (AbsInfo != null)
				{
					num += Primitives.SerializedSizeOfUInt((ulong)AbsInfo.Length);
					byte[] absInfo = AbsInfo;
					foreach (byte value in absInfo)
					{
						num += Primitives.SerializedSizeOfByte(value);
					}
				}
				else
				{
					num += Primitives.SerializedSizeOfUInt(0uL);
				}
				num += Primitives.SerializedSizeOfString(Partition);
				num += Primitives.SerializedSizeOfString(Type);
				num += Primitives.SerializedSizeOfString(PrimaryReadUri);
				return num + Primitives.SerializedSizeOfString(DRReadUri);
			}
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
	}
}
