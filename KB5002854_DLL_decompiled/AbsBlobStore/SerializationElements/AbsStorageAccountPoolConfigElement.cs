using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("AbsStorageAccountPoolConfigElement")]
public class AbsStorageAccountPoolConfigElement : SerializationElementBaseX<AbsStorageAccountPoolConfigElement>
{
	[SerializationAttribute(0)]
	public string PoolLocatorPrefix { get; set; }

	[SerializationAttribute(0)]
	public byte[] ConfigLocatorBytes { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.Position >= positionEndOfItems)
		{
			return;
		}
		PoolLocatorPrefix = Primitives.ReadString(reader);
		if (reader.Position < positionEndOfItems)
		{
			int num = Primitives.ReadInt32(reader);
			ConfigLocatorBytes = new byte[num];
			for (int i = 0; i < num; i = checked(i + 1))
			{
				ConfigLocatorBytes[i] = Primitives.ReadByte(reader);
			}
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteString(writer, PoolLocatorPrefix);
		if (ConfigLocatorBytes != null)
		{
			Primitives.WriteUInt(writer, checked((ulong)ConfigLocatorBytes.Length));
			byte[] configLocatorBytes = ConfigLocatorBytes;
			foreach (byte value in configLocatorBytes)
			{
				Primitives.WriteByte(writer, value);
			}
		}
		else
		{
			Primitives.WriteUInt(writer, 0uL);
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Primitives.SerializedSizeOfString(PoolLocatorPrefix);
				if (ConfigLocatorBytes != null)
				{
					num += Primitives.SerializedSizeOfUInt((ulong)ConfigLocatorBytes.Length);
					byte[] configLocatorBytes = ConfigLocatorBytes;
					foreach (byte value in configLocatorBytes)
					{
						num += Primitives.SerializedSizeOfByte(value);
					}
				}
				else
				{
					num += Primitives.SerializedSizeOfUInt(0uL);
				}
				return num;
			}
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
	}
}
