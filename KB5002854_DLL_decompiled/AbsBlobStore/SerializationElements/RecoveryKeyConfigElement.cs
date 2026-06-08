using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("RecoveryKeyConfigElement")]
public class RecoveryKeyConfigElement : SerializationElementBaseX<RecoveryKeyConfigElement>
{
	[SerializationAttribute(0)]
	public string KeyId { get; set; }

	[SerializationAttribute(0)]
	public byte[] RecoveryKey { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.Position >= positionEndOfItems)
		{
			return;
		}
		KeyId = Primitives.ReadString(reader);
		if (reader.Position < positionEndOfItems)
		{
			int num = Primitives.ReadInt32(reader);
			RecoveryKey = new byte[num];
			for (int i = 0; i < num; i = checked(i + 1))
			{
				RecoveryKey[i] = Primitives.ReadByte(reader);
			}
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteString(writer, KeyId);
		if (RecoveryKey != null)
		{
			Primitives.WriteUInt(writer, checked((ulong)RecoveryKey.Length));
			byte[] recoveryKey = RecoveryKey;
			foreach (byte value in recoveryKey)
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
				num += Primitives.SerializedSizeOfString(KeyId);
				if (RecoveryKey != null)
				{
					num += Primitives.SerializedSizeOfUInt((ulong)RecoveryKey.Length);
					byte[] recoveryKey = RecoveryKey;
					foreach (byte value in recoveryKey)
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
