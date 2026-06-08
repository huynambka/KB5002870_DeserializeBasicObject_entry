using System;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

public class ForensicInfo : ICobaltSerializable, ICloneable
{
	public DateTime CreationTime { get; set; }

	public DateTime LastModifiedTime { get; set; }

	public ForensicInfo()
	{
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		writer.WriteBeginElement(idOfRootElement);
		if (!(writer is IBinarySerializationWriter binarySerializationWriter))
		{
			throw new NotSupportedException();
		}
		ulong num = 0uL;
		checked
		{
			num += DateTimeBinarySerializer.GetBinarySerializedSize(CreationTime);
			num += DateTimeBinarySerializer.GetBinarySerializedSize(LastModifiedTime);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			DateTimeBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, CreationTime);
			DateTimeBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, LastModifiedTime);
			writer.WriteEndElement();
		}
	}

	public static ForensicInfo Deserialize(SerializationReader reader)
	{
		return new ForensicInfo(reader);
	}

	private ForensicInfo(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				CreationTime = DateTimeBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					LastModifiedTime = DateTimeBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected ForensicInfo(ForensicInfo source)
	{
		CreationTime = source.CreationTime;
		LastModifiedTime = source.LastModifiedTime;
	}

	public virtual object Clone()
	{
		return new ForensicInfo(this);
	}
}
