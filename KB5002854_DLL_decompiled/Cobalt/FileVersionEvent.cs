using System;
using Cobalt.Serialization;

namespace Cobalt;

[AutoRandomFromFields]
public class FileVersionEvent : ICobaltSerializable, ICloneable
{
	public int Id { get; set; }

	public VersionEventType Type { get; set; }

	public DateTime Time { get; set; }

	public UserInfo User { get; set; }

	public FileVersionEvent()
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
			num += Int32BinarySerializer.GetBinarySerializedSize(Id);
			num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)Type));
			num += DateTimeBinarySerializer.GetBinarySerializedSize(Time);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			Int32BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Id);
		}
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)Type);
		DateTimeBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Time);
		if (User != null)
		{
			User.Serialize(writer, 2, 0);
		}
		writer.WriteEndElement();
	}

	public static FileVersionEvent Deserialize(SerializationReader reader)
	{
		return new FileVersionEvent(reader);
	}

	private FileVersionEvent(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Id = Int32BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					Type = (VersionEventType)checked((uint)num);
					if (binaryItemGroupReader.MoreItems)
					{
						Time = DateTimeBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					}
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId == 2)
			{
				User = UserInfo.Deserialize((BinarySerializationReader)serializationReader);
			}
		}
	}

	protected FileVersionEvent(FileVersionEvent source)
	{
		Id = source.Id;
		Type = source.Type;
		Time = source.Time;
		User = ((source.User != null) ? ((UserInfo)source.User.Clone()) : null);
	}

	public virtual object Clone()
	{
		return new FileVersionEvent(this);
	}
}
