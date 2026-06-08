using AbsBlobStore.BinarySerialization;

namespace AbsBlobStore.SerializationElements;

[SerializationElement("RecoveryKeyDataElement")]
public class RecoveryKeyDataElement : SerializationElementBaseX<RecoveryKeyDataElement>
{
	[SerializationAttribute(0)]
	public string RecoveryKeyId { get; set; }

	[SerializationAttribute(0)]
	public string TenantKeyId { get; set; }

	[SerializationAttribute(0)]
	public byte[] KEY { get; set; }

	[SerializationAttribute(0)]
	public byte[] IV { get; set; }

	protected override void ReadItemGroup(AbsBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.Position >= positionEndOfItems)
		{
			return;
		}
		RecoveryKeyId = Primitives.ReadString(reader);
		if (reader.Position >= positionEndOfItems)
		{
			return;
		}
		TenantKeyId = Primitives.ReadString(reader);
		if (reader.Position >= positionEndOfItems)
		{
			return;
		}
		int num = Primitives.ReadInt32(reader);
		KEY = new byte[num];
		checked
		{
			for (int i = 0; i < num; i++)
			{
				KEY[i] = Primitives.ReadByte(reader);
			}
			if (reader.Position < positionEndOfItems)
			{
				int num2 = Primitives.ReadInt32(reader);
				IV = new byte[num2];
				for (int j = 0; j < num2; j++)
				{
					IV[j] = Primitives.ReadByte(reader);
				}
			}
		}
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		SerializationHeaderFooters.WriteItemGroupId(writer, 0, SizeItemGroup(0));
		Primitives.WriteString(writer, RecoveryKeyId);
		Primitives.WriteString(writer, TenantKeyId);
		checked
		{
			if (KEY != null)
			{
				Primitives.WriteUInt(writer, (ulong)KEY.Length);
				byte[] kEY = KEY;
				foreach (byte value in kEY)
				{
					Primitives.WriteByte(writer, value);
				}
			}
			else
			{
				Primitives.WriteUInt(writer, 0uL);
			}
			if (IV != null)
			{
				Primitives.WriteUInt(writer, (ulong)IV.Length);
				byte[] iV = IV;
				foreach (byte value2 in iV)
				{
					Primitives.WriteByte(writer, value2);
				}
			}
			else
			{
				Primitives.WriteUInt(writer, 0uL);
			}
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Primitives.SerializedSizeOfString(RecoveryKeyId);
				num += Primitives.SerializedSizeOfString(TenantKeyId);
				if (KEY != null)
				{
					num += Primitives.SerializedSizeOfUInt((ulong)KEY.Length);
					byte[] kEY = KEY;
					foreach (byte value in kEY)
					{
						num += Primitives.SerializedSizeOfByte(value);
					}
				}
				else
				{
					num += Primitives.SerializedSizeOfUInt(0uL);
				}
				if (IV != null)
				{
					num += Primitives.SerializedSizeOfUInt((ulong)IV.Length);
					byte[] iV = IV;
					foreach (byte value2 in iV)
					{
						num += Primitives.SerializedSizeOfByte(value2);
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
